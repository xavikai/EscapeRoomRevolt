using UnityEngine;

namespace EscapeRoomRevolt.Systems.Puzzle
{
    /// <summary>
    /// A numeric keypad or combination lock puzzle.
    /// Inputs can be gathered from UI buttons or 3D interactable buttons.
    /// </summary>
    public class CodePanelPuzzle : PuzzleController
    {
        [Header("Code Settings")]
        [SerializeField] private string _correctCode = "1234";
        [SerializeField] private int _maxCodeLength = 4;
        [SerializeField] private bool _autoCheckWhenFull = true;

        [Header("Variants")]
        [Tooltip("Rolls a different numeric code each playthrough, seeded from SaveManager.RunSeed so it stays the same across a save/reload of this playthrough but differs from the next one. The rolled code is itself persisted in this puzzle's own save data, so loading never rerolls it out from under an already-solved puzzle or a hint the player already read.")]
        [SerializeField] private bool _randomizeCode;

        [Header("Display")]
        [Tooltip("Optional 3D Text Display to show the current code.")]
        [SerializeField] private TMPro.TMP_Text _display3D;
        [Tooltip("Renderer of the LED mesh, or a mesh with a dedicated LED material slot.")]
        [SerializeField] private Renderer _statusLed;
        [Tooltip("Material slot on Status Led (0 is Element 0). Only this slot changes.")]
        [SerializeField, Min(0)] private int _statusLedMaterialIndex;
        [SerializeField] private Color _waitingColor = Color.red;
        [SerializeField] private Color _solvedColor = Color.green;
        
        [Header("Audio")]
        [SerializeField] private AudioClip _beepSound;
        [SerializeField] private AudioClip _successSound;
        [SerializeField] private AudioClip _errorSound;
        [SerializeField] private float _pitchVariance = 0.05f;

        [Header("Accessibility")]
        [Tooltip("Idle LED breathes between these two intensities instead of staying a flat color, so solved/unsolved reads without relying on hue alone.")]
        [SerializeField, Min(0f)] private float _idlePulseSpeed = 2.5f;

        private string _currentInput = "";
        private Coroutine _ledFlash;
        private Material _ledMaterial;
        private Material _originalLedMaterial;
        private bool _ledInitialized;
        private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        private static readonly int ColorProperty = Shader.PropertyToID("_Color");

        public string CurrentInput => _currentInput;
        public bool HasIncorrectAttempt { get; private set; }
        public string KeypadDisplayText => IsSolved ? "OK" :
            HasIncorrectAttempt ? DisplayInput : _currentInput.PadRight(Mathf.Max(1, _maxCodeLength), '-');
        private string DisplayInput => HasIncorrectAttempt ? "ERR" : _currentInput;

        protected override void Awake()
        {
            base.Awake();
            if (_randomizeCode) _correctCode = RollRandomCode();
        }

        private string RollRandomCode()
        {
            System.Random random = new System.Random(ResolveVariantSeed());
            char[] digits = new char[Mathf.Max(1, _maxCodeLength)];
            for (int i = 0; i < digits.Length; i++) digits[i] = (char)('0' + random.Next(10));
            return new string(digits);
        }

        private void Start() => RefreshLed();

        private void InitializeLed()
        {
            if (_ledInitialized || _statusLed == null) return;
            _ledInitialized = true;
            Material[] materials = _statusLed.sharedMaterials;
            if (_statusLedMaterialIndex < 0 || _statusLedMaterialIndex >= materials.Length ||
                materials[_statusLedMaterialIndex] == null) return;

            _originalLedMaterial = materials[_statusLedMaterialIndex];
            _ledMaterial = new Material(_originalLedMaterial);
            if (_ledMaterial.HasProperty(EmissionColor)) _ledMaterial.EnableKeyword("_EMISSION");
            materials[_statusLedMaterialIndex] = _ledMaterial;
            _statusLed.sharedMaterials = materials;
        }

        private void Update()
        {
            if (_ledMaterial == null || IsSolved || _ledFlash != null || _idlePulseSpeed <= 0f) return;
            float pulse = (Mathf.Sin(Time.time * _idlePulseSpeed) + 1f) * .5f;
            SetEmission(_waitingColor, Mathf.Lerp(.4f, 2f, pulse));
        }

        private void SetEmission(Color color, float intensity)
        {
            if (_ledMaterial != null && _ledMaterial.HasProperty(EmissionColor))
                _ledMaterial.SetColor(EmissionColor, color * intensity);
        }

        private void RefreshLed()
        {
            if (_ledFlash != null) { StopCoroutine(_ledFlash); _ledFlash = null; }
            InitializeLed();
            if (_ledMaterial == null) return;

            Color color = IsSolved ? _solvedColor : _waitingColor;
            if (_ledMaterial.HasProperty(BaseColor)) _ledMaterial.SetColor(BaseColor, color);
            else if (_ledMaterial.HasProperty(ColorProperty)) _ledMaterial.SetColor(ColorProperty, color);
            SetEmission(color, 2f);
        }

        private void OnDisable()
        {
            if (_ledFlash != null) RefreshLed();
        }

        protected override void OnDestroy()
        {
            if (_ledMaterial != null)
            {
                if (_statusLed != null)
                {
                    Material[] materials = _statusLed.sharedMaterials;
                    if (_statusLedMaterialIndex >= 0 && _statusLedMaterialIndex < materials.Length &&
                        materials[_statusLedMaterialIndex] == _ledMaterial)
                    {
                        materials[_statusLedMaterialIndex] = _originalLedMaterial;
                        _statusLed.sharedMaterials = materials;
                    }
                }
                Destroy(_ledMaterial);
            }
            base.OnDestroy();
        }

        /// <summary>Adds a digit/character to the current input sequence.</summary>
        public void InputDigit(string digit)
        {
            if (IsSolved) return;

            if (digit == "C")
            {
                ClearInput();
                return;
            }

            SetInProgress();
            
            if (_currentInput.Length < _maxCodeLength)
            {
                HasIncorrectAttempt = false;
                _currentInput += digit;
                UpdateDisplay();
                
                if (_beepSound != null && EscapeRoomRevolt.Systems.Audio.AudioManager.Instance != null)
                {
                    EscapeRoomRevolt.Systems.Audio.AudioManager.Instance.PlaySoundAt(_beepSound, transform.position, 1f, _pitchVariance);
                }
            }

            if (_autoCheckWhenFull && _currentInput.Length == _maxCodeLength)
            {
                SubmitCode();
            }
        }

        /// <summary>Checks if the current input matches the correct code.</summary>
        public void SubmitCode()
        {
            if (IsSolved) return;

            if (_currentInput == _correctCode)
            {
                if (_successSound != null && EscapeRoomRevolt.Systems.Audio.AudioManager.Instance != null)
                {
                    EscapeRoomRevolt.Systems.Audio.AudioManager.Instance.PlaySoundAt(_successSound, transform.position);
                }
                Solve();
            }
            else
            {
                if (_errorSound != null && EscapeRoomRevolt.Systems.Audio.AudioManager.Instance != null)
                {
                    EscapeRoomRevolt.Systems.Audio.AudioManager.Instance.PlaySoundAt(_errorSound, transform.position);
                }
                _currentInput = "";
                HasIncorrectAttempt = true;
                UpdateDisplay();
                Fail("Incorrect code");
                if (_ledMaterial != null && isActiveAndEnabled && HasIncorrectAttempt)
                {
                    if (_ledFlash != null) StopCoroutine(_ledFlash);
                    _ledFlash = StartCoroutine(FlashLed());
                }
            }
        }

        private System.Collections.IEnumerator FlashLed()
        {
            SetEmission(_waitingColor, 2f);
            yield return new WaitForSeconds(0.2f);
            SetEmission(_waitingColor, .5f);
            yield return new WaitForSeconds(0.1f);
            SetEmission(_waitingColor, 2f);
            yield return new WaitForSeconds(0.2f);
            _ledFlash = null;
        }

        /// <summary>Clears the current input.</summary>
        public void ClearInput()
        {
            if (IsSolved) return;
            _currentInput = "";
            HasIncorrectAttempt = false;
            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            if (_display3D != null)
            {
                _display3D.text = DisplayInput;
            }
        }

        protected override void OnPuzzleCompleted()
        {
            base.OnPuzzleCompleted();
            HasIncorrectAttempt = false;
            _currentInput = _correctCode;
            UpdateDisplay();
            RefreshLed();
        }

        protected override void OnPuzzleReset()
        {
            ClearInput();
            RefreshLed();
        }

        [System.Serializable]
        private sealed class CodePanelSaveData
        {
            public int stateIndex;
            public string chosenCode;
        }

        public override string SaveData()
        {
            return JsonUtility.ToJson(new CodePanelSaveData { stateIndex = (int)State, chosenCode = _correctCode });
        }

        public override void LoadData(string json)
        {
            // Restore the rolled code first: base.LoadData runs OnPuzzleCompleted for a solved
            // panel, which writes the correct code on the display.
            CodePanelSaveData data = JsonUtility.FromJson<CodePanelSaveData>(json);
            if (data != null && !string.IsNullOrEmpty(data.chosenCode)) _correctCode = data.chosenCode;
            base.LoadData(json);
            if (data != null && !IsSolved) OnPuzzleReset();
        }
    }
}
