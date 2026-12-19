## Overview ##

WalkableGround tiles must import with their asset configurations plus a hidden layer entitled "Collider".

The Collider is a "heightmap", where for every x position in the sprite, there exists precisely one pixel (of any colour, as long as it's alpha value is non-zero) at some height.

Heights are then read from each sprite to generate a polygonal collider, by interpolating all points together into a curved collider. 

## Validator ##

Will throw an error on an imported resource if:

(a) We do not have a "Collider" layer in an asset marked "Ground"
(b) The heightmap drawn does not cover all x positions within the file
(c) The heightmap contains a step with a gradient of more than 2 pixels

## YOU MUST: ##

TODO: Make it do by index ordering, top layer is the front, middle is the collider/path and the bottom layer is the behind 

1. Import ground tile assets with a hidden layer called PRECISELY "Path"
2. Add an EdgeCollider2D component to it.
3. Add a GroundSurface component to it.


###
Written by Oscar Horner on 19/11/2026
###

