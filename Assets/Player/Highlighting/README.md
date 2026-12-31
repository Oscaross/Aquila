The highlight-and-point system is what allows the player to hover over, select and interact with objects to fire functions.

To make an object highlightable:

1. The root GameObject of the highlightable object must implement the IInteractable interface.
2. Any sprites that need to be outlined must have a Collider2D object that generates a physics mesh shape that enables the highlight to be drawn.
3. Highlightable sprites must have the "Selectable" layer so the highlighting system can find them.

Clashing layers will be flagged by a warning in the console.

The system supports instant highlighting (0s delay), and also n seconds of delay, where the user must hold left click to confirm an action.
