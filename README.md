# 465Prototype

This is the Devlog

I failed to reduce scope. I coded the death plane in under an hour and decided to use the remaining 2 weeks to try and accomplish the p1 goal of vertical movement, but the way my movement code works is that the platforms all are static on the y plane, so they can't move up and down. Changing how the platforms move on a fundamental level in a way that lets the platforms move horizontally and vertically without issues is an incredibly difficult process. I continued trying to make this work until the last minute, and I failed to do so. I reverted the project to a functional state with a death plane that resets the positions of everything.

I will not attempt to include vertical movement in the final build, this project will progress without it.

The death plane code is very simple; when the player touches a collider it checks if the collider is the death plane's collider, and if it is the player reloads the current scene.

-------------------------

This is the final devlog/postmortem

The game is finished; It opens on a start menu, ends with a victory screen, and it's possible to fail and return to the start menu without the use of the editor. I built the level and menus and coded the new death plane, victory plane, and the UI manager in a day, but there were many bugs to fix. At some point I attempted to make a skybox by putting in a sphere and inverting it, and in order to make the lighting work I changed a setting I have since forgotten and cannot put back. Because there was no global illumination or reflection anymore, I had to reshape the level and I think this constraint inspired a better design than I initially devised.


I remade my project from scratch for the second deliverable, I reworked the platform code to handle everything inside the player instead of having a script in every platform, and ever since making this change the platforms have not been an issue, all the bugs have been with the delicate assembly of the player's body.
The hardest part of this by far has been the raycast. I check if the player is on a platform or the ground with a raycast down from the player's rigidbody, and keeping the player's rigidbody and the playerObject perfectly aligned and spaced has been a struggle, repeatedly while testing the final level I had to readjust it because I found that certain slopes were putting the ground below the raycast's end.
At the start of the semester when I picked this mechanic, I was expecting to develop it into something vertical, but I have not. The platforms can never move up, and all the verticality is done via jumping or walking up a slope. I am disappointed in my final product, it meets my standard of quality but I feel that I gave up too soon, that I did not try hard enough to make the vertical platform motion work, but this class' focus has been largely on scope, and I have certainly reduced my scope since the beginning.
