# Clean item icons

`originals/` contains the generated source art. The game-facing PNGs keep the same filenames and
Unity `.meta` files in `Assets/Project/Resources/PassiveItems/`.

Regenerate the cleaned icons from the project root:

```sh
ruby Design/UIRedesign/item-icons/clean_item_icons.rb
```

Then open `preview.html` to compare every icon at the 76 px size used by the item slots.
