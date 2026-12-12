Tree sprites are a type of ContentAsset that are fetched by the database. We have a number of species of tree, and a ScriptableObject of type "TreeSpecies" that holds the references to the sprite assets.

Each tree sprite must have a layer structure as follows:

Trunk (the branches + the trunk of the tree. Does NOT include the tree's stump. Basically anything wooden that won't persist after the tree is chopped)
Leaves (the leaves)
Stump (the stump left behind after the tree is cut down. It persists for a while to show a tree was there, and does not rotate when the tree is chopped)

For each NEW SPECIES, we also need a Sapling object for each species type. This only applies to one species type though, so we don't need a new sapling for all
10 birch trees for example, just a birch sapling that is rendered when the tree has a species type of "Birch".

###
Written by Oscar Horner on 11/12/2026
###