# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
There is a problem I encountered was creating Prefabs. Since my game contains multiple food items such as cupcakes, donuts, cookies, I needed each item to have similar components including a Rigidbody2D, a Box Collider 2D. And I realized that manually adding and configuring these components for every item would be time consuming. I wanted to find a more efficient way to create multiple items that shared the same functionality.

In order to solve this problem, I first created a Cupcake GameObject and configured all the necessary components. I attached the `Kickable` script and assigned its `_rigidbody` reference that the `Kick()` method could apply force to the item using `AddForce()` with `ForceMode2D.Impulse`. Then, I created a Prefabs folder and dragged the Cupcake GameObject from the Hierarchy into the folder. And I created multiple instances of this Prefab and changed their Sprite Renderer sprites to represent different food items. In this way, this solution allowed me to reuse the same kicking functionality across different items while customizing their appearances. Through this problem, I have a better understanding of Prefab instances, and how reusable GameObjects can improve the efficiency.

### Milestone 2
There is one technical problem when I developing my final game was implementing an item rarity system using an enum. At first I considered using integers to represent different rarities, but soon I realized this could make my code difficult to read and manage. To solve this problem, I created an enum called `ItemRarity` in my `Kickable.cs` with: `Common`, `Uncommon`, and `Rare`. I also declared a serialized member variable called `_rarity`, in this way it allowed me to assign each item's rarity directly through a dropdown menu in the Unity Inspector without modifying the code for individual items. 

Next,I modified the `Kick()` method in the `Kickable` class to pass both the kicked GameObject and its rarity to the `Kicked()` method in the `GameController` class. Inside `Kicked()`, I used Switch to determine the item rarity and increment the corresponding counter. I then used the `UpdatePointsText()` method in the `HUD` class to update the scoring UI. At last, I gained a better understanding of enums, switch statements, and communication.

## Playtesting Reports
### Milestone 1
#### Report 1
This game overall is pretty polished, but some of the item's hit box is a little bit bigger.

#### Report 2
The control of the cat sometimes is not that accurate, for instance sometimes you cannot jump after immediately landing. 

### Milestone 2
#### Report 1
The game is cool, but sometime the decorations may disappear, but it seems to be a problem of web game renderer.

#### Report 2
Nice game! I like your level design. Maybe you can level up the difficulty next time!

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)
