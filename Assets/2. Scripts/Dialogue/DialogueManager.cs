using System;
using UnityEngine;
using static Deforestation.Dialogue.DialogueData;

namespace Deforestation.Dialogue
{
	[RequireComponent(typeof(AudioSource))]
	public class DialogueManager : MonoBehaviour
	{
		#region Properties
		public event Action<DialogueLine> OnDialogueLineChanged;
		public event Action OnDialogueStarted;
		public event Action OnDialogueEnded;
		public bool IsDialogueActive => _isDialogueActive;
		#endregion

		#region Fields
		[SerializeField] private AudioSource _dialogueAudioSource;

		private DialogueData _currentDialogue;
		private int _currentLineIndex;
		private bool _isDialogueActive;
		private bool _usingTimedAudio;
		private bool _isPaused;
		#endregion

		#region Unity Callbacks
		// Start is called before the first frame update
		void Start()
		{
			if (_dialogueAudioSource == null)
			{
				_dialogueAudioSource = GetComponent<AudioSource>();
			}

			_dialogueAudioSource.playOnAwake = false;
		}

		// Update is called once per frame
		void Update()
		{
			if (!_isDialogueActive || _isPaused)
				return;

			if (Input.GetKeyDown(KeyCode.Return))
			{
				NextLine();
				return;
			}

			if (_usingTimedAudio)
			{
				UpdateTimedDialogue();
			}
		}


		#endregion

		#region Public Methods
		public void StartDialogue(DialogueData dialogueData)
		{
			Debug.Log("Starting dialogue: " + dialogueData.name);

			if (dialogueData == null ||
				dialogueData.dialogueLines == null ||
				dialogueData.dialogueLines.Count == 0)
				return;

			StopCurrentDialogue(false);

			_currentDialogue = dialogueData;
			_currentLineIndex = -1;
			_isDialogueActive = true;
			_isPaused = false;

			_usingTimedAudio = _currentDialogue.dialogueAudio != null;

			OnDialogueStarted?.Invoke();

			if (_usingTimedAudio)
			{
				_dialogueAudioSource.clip = _currentDialogue.dialogueAudio;
				_dialogueAudioSource.time = 0f;
				_dialogueAudioSource.Play();
				Debug.Log("Audio playing: " + _dialogueAudioSource.isPlaying);

				UpdateTimedDialogue();
			}
			else
			{
				NextLine();
			}
		}
		#endregion

		#region Private Methods
		private void UpdateTimedDialogue()
		{
			float audioTime = _dialogueAudioSource.time;

			int matchingLine = -1;

			for (int i = 0; i < _currentDialogue.dialogueLines.Count; i++)
			{
				DialogueLine line = _currentDialogue.dialogueLines[i];

				if (audioTime >= line.startTime &&
					audioTime < line.endTime)
				{
					matchingLine = i;
					break;
				}
			}

			// Cambiar el texto solo cuando cambia la frase.
			if (matchingLine != _currentLineIndex)
			{
				_currentLineIndex = matchingLine;

				if (_currentLineIndex >= 0)
					DisplayLine(_currentLineIndex);
			}

			// Terminar cuando acaba la grabación completa.
			if (audioTime >= _currentDialogue.dialogueAudio.length)
				EndDialogue();
		}

		private void NextLine()
		{
			if (!_isDialogueActive)
				return;

			_currentLineIndex++;

			if (_currentLineIndex < _currentDialogue.dialogueLines.Count)
			{
				if (_usingTimedAudio && _dialogueAudioSource != null)
				{
					_dialogueAudioSource.time = _currentDialogue.dialogueLines[_currentLineIndex].startTime;

					if (!_dialogueAudioSource.isPlaying)
						_dialogueAudioSource.Play();
				}
			}
			else
			{
				EndDialogue();
			}
		}

		private void DisplayLine(int index)
		{
			DialogueLine line = _currentDialogue.dialogueLines[index];
			OnDialogueLineChanged?.Invoke(line);
		}

		public void PauseDialogue()
		{
			if (!_isDialogueActive || _isPaused)
				return;

			_isPaused = true;

			if (_usingTimedAudio && _dialogueAudioSource.isPlaying)
				_dialogueAudioSource.Pause();
		}

		public void ResumeDialogue()
		{
			if (!_isDialogueActive || !_isPaused)
				return;

			_isPaused = false;

			if (_usingTimedAudio)
				_dialogueAudioSource.UnPause();
		}

		public void StopCurrentDialogue()
		{
			StopCurrentDialogue(true);
		}

		private void StopCurrentDialogue(bool notifyListeners)
		{
			if (_dialogueAudioSource != null)
				_dialogueAudioSource.Stop();

			if (!_isDialogueActive)
				return;

			_isDialogueActive = false;
			_isPaused = false;
			_usingTimedAudio = false;

			if (notifyListeners)
				OnDialogueEnded?.Invoke();
		}


		private void EndDialogue()
		{
			if (!_isDialogueActive)
				return;

			_isDialogueActive = false;
			_isPaused = false;

			if (_dialogueAudioSource != null)
				_dialogueAudioSource.Stop();

			if (!GameController.Instance.MachineModeOn)
			{
				GameController.Instance.PlayerController.enabled = true;
				Cursor.lockState = CursorLockMode.Locked;
				Cursor.visible = false;
			}
			else
			{
				Cursor.lockState = CursorLockMode.None;
				Cursor.visible = true;
			}

			OnDialogueEnded?.Invoke();
		}

		private void OnDisable()
		{
			if (_dialogueAudioSource != null)
				_dialogueAudioSource.Stop();
		}
		#endregion

	}
}