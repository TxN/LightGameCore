#if UNITY_2017_1_OR_NEWER
using System;
using System.Collections.Generic;
using UnityEngine;

namespace SMGCore {
	public static class SingletonResetRegistry {
		static readonly List<Action> _resetActions = new List<Action>();

		public static bool IsQuitting { get; private set; }

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		static void OnSubsystemRegistration() {
			IsQuitting = false;
			Application.quitting -= OnApplicationQuitting;
			Application.quitting += OnApplicationQuitting;
			ResetAll();
		}

#if UNITY_EDITOR
		[UnityEditor.InitializeOnLoadMethod]
		static void RegisterEditorCallbacks() {
			UnityEditor.EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
			UnityEditor.EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
		}

		static void OnPlayModeStateChanged(UnityEditor.PlayModeStateChange state) {
			if ( state == UnityEditor.PlayModeStateChange.EnteredEditMode ) {
				IsQuitting = false;
				ResetAll();
			}
		}
#endif

		static void OnApplicationQuitting() {
			IsQuitting = true;
		}

		public static void Register(Action resetAction) {
			if ( resetAction == null ) {
				return;
			}
			_resetActions.Add(resetAction);
		}

		public static void ResetAll() {
			for ( int i = 0; i < _resetActions.Count; i++ ) {
				_resetActions[i]();
			}
		}

#if UNITY_EDITOR
		public static void SetQuittingForTests(bool isQuitting) {
			IsQuitting = isQuitting;
		}
#endif
	}
}
#endif
