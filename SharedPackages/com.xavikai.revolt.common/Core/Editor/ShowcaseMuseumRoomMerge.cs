using System.Collections.Generic;
using System.Text.RegularExpressions;
using EscapeRoomRevolt.Systems.Feedback;
using EscapeRoomRevolt.Systems.Interaction;
using EscapeRoomRevolt.Systems.Puzzle;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EscapeRoomRevolt.EditorTools
{
    /// <summary>
    /// One-shot update of the showcase museum to the current authoring tools:
    /// sequence and melody are one puzzle, so room 4 becomes "Sequence and melody" and the old
    /// melody room 9 is removed; the rooms after it move up one slot (10→9 … 14→13).
    /// Doors, cabinets and drawers already share room 1 and the same Door component; only the
    /// room sign changes. Undo (Ctrl+Z) reverts the whole update while the scene is open.
    /// </summary>
    public static class ShowcaseMuseumRoomMerge
    {
        private const string MuseumPath = "Assets/_EscapeRoomTemplate/Scenes/ShowcaseMuseum.unity";
        private const string MuseumVRPath = "Assets/_EscapeRoomTemplate/Scenes/ShowcaseMuseumVR.unity";
        private const string MergedRoomName = "Room04_SequenceMelody";
        private const string OldMelodyRoomName = "Room09_MelodyPuzzle";
        private const string OldExpansionName = "EscapeRoomExpansion_Rooms11_13";
        internal const string ExpansionName = "EscapeRoomExpansion_Rooms10_12";

        private static readonly string[] StepIds = { "Red", "Green", "Blue" };
        private static readonly string[] ButtonNames = { "RedButton_Logic", "GreenButton_Logic", "BlueButton_Logic" };
        private static readonly string[] NoteNames = { "NoteButton_A", "NoteButton_B", "NoteButton_C" };

        // Old room name → new room name and old number → new number. Each room moves to the
        // previous slot: the other side of the corridor and 5 m back.
        private static readonly (string from, string to, int oldNumber)[] MovedRooms =
        {
            ("Room10_PipePuzzle", "Room09_PipePuzzle", 10),
            ("Room11_MultiStageChain", "Room10_MultiStageChain", 11),
            ("Room12_IndependentHazards", "Room11_IndependentHazards", 12),
            ("Room13_NumberWheels", "Room12_NumberWheels", 13),
            ("Room14_LinkedLights", "Room13_LinkedLights", 14),
        };

        [MenuItem("Escape Room Framework/Demo/Update Museum Rooms (Sequence + Melody)", priority = 47)]
        public static void ApplyToOpenScene()
        {
            if (Application.isPlaying)
            {
                EditorUtility.DisplayDialog("Museum", "Stop Play mode first.", "OK");
                return;
            }

            Scene scene = SceneManager.GetActiveScene();
            if (!EditorUtility.DisplayDialog("Museum",
                    $"Update '{scene.name}'?\n\n• Room 4 becomes Sequence + Melody.\n• The melody room (9) is removed.\n• Rooms 10–14 become 9–13.\n\nCtrl+Z undoes it. Save the scene afterwards.",
                    "Update", "Cancel"))
                return;

            string report = Apply(scene);
            Debug.Log("[Escape Room Framework] " + report);
            EditorUtility.DisplayDialog("Museum", report, "OK");
        }

        [MenuItem("Escape Room Framework/Demo/Update Both Museum Scenes (PC + VR)", priority = 48)]
        public static void ApplyToBothScenes()
        {
            if (Application.isPlaying || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            string previous = SceneManager.GetActiveScene().path;
            var log = new List<string>();

            foreach (string path in new[] { MuseumPath, MuseumVRPath })
            {
                if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) == null)
                {
                    log.Add($"{path}: not found.");
                    continue;
                }
                Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                log.Add(Apply(scene));
                EditorSceneManager.SaveScene(scene);
            }

            if (!string.IsNullOrEmpty(previous) && previous != MuseumPath && previous != MuseumVRPath)
                EditorSceneManager.OpenScene(previous, OpenSceneMode.Single);

            string report = string.Join("\n\n", log);
            Debug.Log("[Escape Room Framework] " + report);
            EditorUtility.DisplayDialog("Museum", report, "OK");
        }

        internal static string Apply(Scene scene)
        {
            if (Find(scene, MergedRoomName) != null && Find(scene, OldMelodyRoomName) == null)
                return $"{scene.name}: already updated, nothing to do.";

            GameObject melodyRoom = Find(scene, OldMelodyRoomName);
            GameObject sequenceObject = Find(scene, "SequencePuzzleController");
            SequencePuzzle sequence = sequenceObject != null ? sequenceObject.GetComponent<SequencePuzzle>() : null;
            if (melodyRoom == null || sequence == null)
                return $"{scene.name}: this is not the showcase museum (missing {OldMelodyRoomName} or SequencePuzzleController).";

            Undo.IncrementCurrentGroup();
            Undo.SetCurrentGroupName("Update museum rooms");
            int undoGroup = Undo.GetCurrentGroup();
            var notes = new List<string>();

            MergeSequenceAndMelody(scene, sequence, melodyRoom, notes);
            MoveFollowingRooms(scene, notes);
            UpdateSigns(scene, notes);

            Undo.CollapseUndoOperations(undoGroup);
            EditorSceneManager.MarkSceneDirty(scene);
            return $"{scene.name} updated:\n- " + string.Join("\n- ", notes);
        }

        // ── Room 4: one Sequence Puzzle with notes and a playback button ──────────────

        private static void MergeSequenceAndMelody(Scene scene, SequencePuzzle sequence, GameObject melodyRoom,
            List<string> notes)
        {
            // Group the room-4 pieces so the playback button can find every step button.
            var container = new GameObject(MergedRoomName);
            Undo.RegisterCreatedObjectUndo(container, "Create merged room");
            SceneManager.MoveGameObjectToScene(container, scene);
            container.transform.position = new Vector3(6f, 0f, 20f);

            Undo.SetTransformParent(sequence.transform, container.transform, "Group sequence");
            GameObject hints = Find(scene, "Room04_SequenceHints");
            if (hints != null) Undo.SetTransformParent(hints.transform, container.transform, "Group hints");

            var noteSources = new List<AudioSource>();
            foreach (string noteName in NoteNames)
            {
                GameObject note = Find(scene, noteName);
                noteSources.Add(note != null ? note.GetComponent<AudioSource>() : null);
            }

            int wired = 0;
            for (int i = 0; i < ButtonNames.Length; i++)
            {
                GameObject button = Find(scene, ButtonNames[i]);
                if (button == null) continue;
                Undo.SetTransformParent(button.transform, container.transform, "Group button");
                ConvertButton(button, sequence, StepIds[i], noteSources[i]);
                wired++;
            }
            notes.Add($"Room 4: {wired} colour buttons now play a note and use Sequence Step Button (stay pressed while the attempt is right).");
            if (noteSources.Contains(null))
                notes.Add("Warning: some melody-room notes were missing; assign an Audio Clip to each colour button's Audio Source.");

            Undo.RecordObject(sequence, "Rename sequence");
            var sequenceSo = new SerializedObject(sequence);
            sequenceSo.FindProperty("_puzzleName").stringValue = "Secuencia y melodía";
            sequenceSo.ApplyModifiedProperties();

            // Reuse the melody room's playback button and solved sound.
            GameObject clue = Find(scene, "MelodyClue_Player");
            if (clue != null)
            {
                Undo.SetTransformParent(clue.transform, container.transform, "Move playback button");
                Undo.RecordObject(clue.transform, "Place playback button");
                clue.transform.position = new Vector3(6f, .9f, 18.4f);
                clue.transform.rotation = Quaternion.identity;
                MelodyPlayer player = clue.GetComponent<MelodyPlayer>();
                if (player != null)
                {
                    Undo.RecordObject(player, "Point playback at room 4");
                    var playerSo = new SerializedObject(player);
                    playerSo.FindProperty("_sequence").objectReferenceValue = sequence;
                    playerSo.FindProperty("_buttonRoot").objectReferenceValue = container.transform;
                    playerSo.ApplyModifiedProperties();
                }
                notes.Add("Room 4: 'Escuchar la melodía' button moved from room 9; it plays the current solution.");
            }

            GameObject solvedSound = Find(scene, "SolvedSound", melodyRoom.transform);
            if (solvedSound != null && solvedSound.TryGetComponent(out AudioSource solvedSource))
            {
                Undo.SetTransformParent(solvedSound.transform, sequence.transform, "Move solved sound");
                Undo.RecordObject(solvedSound.transform, "Place solved sound");
                solvedSound.transform.localPosition = Vector3.up;
                Undo.RecordObject(sequence, "Play solved sound");
                UnityEventTools.AddVoidPersistentListener(sequence.OnSolvedEvent, solvedSource.Play);
            }

            Undo.DestroyObjectImmediate(melodyRoom);
            notes.Add("Room 9 (melody) removed.");
        }

        private static void ConvertButton(GameObject button, SequencePuzzle sequence, string stepId, AudioSource noteTemplate)
        {
            ButtonFeedback feedback = button.GetComponent<ButtonFeedback>();
            if (feedback == null) feedback = Undo.AddComponent<ButtonFeedback>(button);

            AudioSource note = button.GetComponent<AudioSource>();
            if (note == null) note = Undo.AddComponent<AudioSource>(button);
            if (noteTemplate != null) EditorUtility.CopySerialized(noteTemplate, note);
            note.playOnAwake = false;

            Undo.RecordObject(feedback, "Configure button feedback");
            var feedbackSo = new SerializedObject(feedback);
            feedbackSo.FindProperty("_audioSource").objectReferenceValue = note;
            feedbackSo.FindProperty("_pressMode").enumValueIndex = (int)ButtonPressMode.ReleaseOnWrongSequence;
            feedbackSo.ApplyModifiedProperties();

            SequenceStepButton step = button.GetComponent<SequenceStepButton>();
            if (step == null) step = Undo.AddComponent<SequenceStepButton>(button);
            var stepSo = new SerializedObject(step);
            stepSo.FindProperty("_puzzle").objectReferenceValue = sequence;
            stepSo.FindProperty("_stepId").stringValue = stepId;
            stepSo.FindProperty("_feedback").objectReferenceValue = feedback;
            stepSo.ApplyModifiedProperties();

            // The step button now feeds the puzzle and plays the press + note itself.
            InteractableTrigger trigger = button.GetComponent<InteractableTrigger>();
            if (trigger == null) return;
            Undo.RecordObject(trigger, "Rewire button");
            for (int i = trigger.OnInteractEvent.GetPersistentEventCount() - 1; i >= 0; i--)
                UnityEventTools.RemovePersistentListener(trigger.OnInteractEvent, i);
            UnityEventTools.AddVoidPersistentListener(trigger.OnInteractEvent, step.Press);
            EditorUtility.SetDirty(trigger);
        }

        // ── Rooms 10–14 → 9–13 ─────────────────────────────────────────────────────────

        private static void MoveFollowingRooms(Scene scene, List<string> notes)
        {
            GameObject expansion = Find(scene, OldExpansionName);
            if (expansion != null)
            {
                Undo.RecordObject(expansion, "Rename expansion");
                expansion.name = ExpansionName;
            }

            foreach ((string from, string to, int oldNumber) in MovedRooms)
            {
                GameObject room = Find(scene, from);
                if (room == null) continue; // the VR museum has no linked-lights room
                int newNumber = oldNumber - 1;
                Vector3 offset = SlotCenter(newNumber) - SlotCenter(oldNumber);
                Undo.RecordObject(room.transform, "Move room");
                room.transform.position += offset;
                Undo.RecordObject(room, "Rename room");
                room.name = to;
                Renumber(room.transform, oldNumber, newNumber);
                notes.Add($"{from} → {to}");
            }

            // The pipe room's floor sign lived in Environment beside the old slot-9 sign.
            TextMesh oldPipeNumber = FindText(scene, "RoomNumberText", "10");
            TextMesh oldPipeDescription = FindText(scene, "RoomDescriptionText", t => t.StartsWith("Tuber"));
            TextMesh slot9Description = FindText(scene, "RoomDescriptionText", t => t.StartsWith("Melod"));
            if (slot9Description != null && oldPipeDescription != null)
            {
                SetText(slot9Description, oldPipeDescription.text);
                Undo.DestroyObjectImmediate(oldPipeDescription.gameObject);
            }
            if (oldPipeNumber != null) Undo.DestroyObjectImmediate(oldPipeNumber.gameObject);
        }

        // Odd rooms are on the left (x = -6), even rooms on the right; room n is centred at z = 5n.
        private static Vector3 SlotCenter(int number) =>
            new Vector3(number % 2 == 1 ? -6f : 6f, 0f, 5f * number);

        private static void Renumber(Transform room, int oldNumber, int newNumber)
        {
            var prefix = new Regex($"^\\s*{oldNumber}(?=\\s*·)");
            foreach (TMP_Text text in room.GetComponentsInChildren<TMP_Text>(true))
            {
                string updated = text.text == oldNumber.ToString()
                    ? newNumber.ToString()
                    : prefix.Replace(text.text, newNumber.ToString(), 1);
                if (updated == text.text) continue;
                Undo.RecordObject(text, "Renumber room");
                text.text = updated;
                EditorUtility.SetDirty(text);
            }
            foreach (TextMesh text in room.GetComponentsInChildren<TextMesh>(true))
            {
                string updated = text.text == oldNumber.ToString()
                    ? newNumber.ToString()
                    : prefix.Replace(text.text, newNumber.ToString(), 1);
                if (updated != text.text) SetText(text, updated);
            }
        }

        // ── Signs ──────────────────────────────────────────────────────────────────────

        private static void UpdateSigns(Scene scene, List<string> notes)
        {
            TextMesh room4 = FindText(scene, "RoomDescriptionText", t => t.StartsWith("Secuencia"));
            if (room4 != null) SetText(room4, "Secuencia y melodía: escucha la pista y pulsa en orden");

            TextMesh room1 = FindText(scene, "RoomDescriptionText", t => t.StartsWith("Puertas"));
            if (room1 != null) SetText(room1, "Puertas, armarios y cajones: un mismo componente Door");

            // Escape Room template: no Survival Horror wording.
            TextMesh title = FindText(scene, "Showcase_Title", t => t.Contains("SURVIVAL"));
            if (title != null) SetText(title, "ESCAPE ROOM\nMUESTRA DE SISTEMAS");

            notes.Add("Signs updated (rooms 1, 4 and the entrance title).");
        }

        // ── Helpers ────────────────────────────────────────────────────────────────────

        private static GameObject Find(Scene scene, string name, Transform under = null)
        {
            IEnumerable<GameObject> roots = under != null ? new[] { under.gameObject } : scene.GetRootGameObjects();
            foreach (GameObject root in roots)
                foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
                    if (t.name == name) return t.gameObject;
            return null;
        }

        private static TextMesh FindText(Scene scene, string objectName, string exact) =>
            FindText(scene, objectName, t => t == exact);

        private static TextMesh FindText(Scene scene, string objectName, System.Func<string, bool> match)
        {
            foreach (GameObject root in scene.GetRootGameObjects())
                foreach (TextMesh text in root.GetComponentsInChildren<TextMesh>(true))
                    if (text.name == objectName && text.text != null && match(text.text)) return text;
            return null;
        }

        private static void SetText(TextMesh text, string value)
        {
            Undo.RecordObject(text, "Update sign");
            text.text = value;
            EditorUtility.SetDirty(text);
        }
    }
}
