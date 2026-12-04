INCLUDE Common.ink

EXTERNAL evnt_TransitionToClip(clipName, transitionTime)

//Fallback functions
=== function evnt_TransitionToClip(clipName, transitionTime) ===
#NEXT_EVENT: Transition to clip {clipName}, and show next line after {transitionTime} seconds

//Event Wrappers
=== function TransitionToClip(clipName, transitionTime) ===
~ evnt_TransitionToClip(clipName, transitionTime)
~ SignalEvent()