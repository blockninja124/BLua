# BLua

_A timberborn mod_

[Steam workshop page](https://steamcommunity.com/sharedfiles/filedetails/?id=3726189805)

**Adds the Scripter, a block to control automation with Lua scripts!**

This new block costs **1.5k science** to unlock, costs Metal Beams + Extract + Bot heads to build. This high cost is because of its pretty overpowered nature, it can entirely replace multiple relays, with its only limit being a single output per scripter block.

In the block you can write a Lua script, using all of the standard lua api. You must finish by returning a boolean to set the automation output value of the scripter.

---

Some additional functions have been added to the Lua api, for use in automation:

`getAuto(string): boolean`

Gets an automation block by its string name, and returns the boolean state of that block.
For example `return getAuto("Weather Station 1")` would simply mirror the value of the weather station 1.

`setColor(string)`

Sets the light color of the scripter. Can use either color names ("red", "green", etc) or a hex code ("#RRGGBB")

`setColorRGB(float, float, float)`

Sets the light color of the scripter. Uses a float value between 0 and 1 for red, green and blue values.

`setColorStrength(float)`

Sets the brightness of the scripters light. Uses a range of 0 to 10.

---

This was made for the [Timberborn mod contest](https://store.steampowered.com/news/app/1062090/view/502856256328827000)
