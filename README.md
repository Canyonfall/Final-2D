# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
There is a problem I encountered was creating Prefabs. Since my game contains multiple food items such as cupcakes, donuts, cookies, I needed each item to have similar components including a Rigidbody2D, a Box Collider 2D. And I realized that manually adding and configuring these components for every item would be time consuming. I wanted to find a more efficient way to create multiple items that shared the same functionality.

In order to solve this problem, I first created a Cupcake GameObject and configured all the necessary components. I attached the `Kickable` script and assigned its `_rigidbody` reference that the `Kick()` method could apply force to the item using `AddForce()` with `ForceMode2D.Impulse`. Then, I created a Prefabs folder and dragged the Cupcake GameObject from the Hierarchy into the folder. And I created multiple instances of this Prefab and changed their Sprite Renderer sprites to represent different food items. In this way, this solution allowed me to reuse the same kicking functionality across different items while customizing their appearances. Through this problem, I have a better understanding of Prefab instances, and how reusable GameObjects can improve the efficiency.

### Milestone 2
TODO.

## Playtesting Reports
### Milestone 1
#### Report 1
This game overall is pretty polished, but some of the item's hit box is a little bit bigger.

#### Report 2
The control of the cat sometimes is not that accurate, for instance sometimes you cannot jump after immediately landing. 

### Milestone 2
#### Report 1
TODO.

#### Report 2
TODO.

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)
