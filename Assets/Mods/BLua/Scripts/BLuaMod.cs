using Timberborn.ModManagerScene;
using UnityEngine;
using Lua;
using System;

namespace Mods.BLua.Scripts {
  public class BLuaMod : IModStarter
  {
    public async void StartMod(IModEnvironment modEnvironment) {
      // Create a LuaState
      var state = LuaState.Create();

      // Execute a Lua script string with DoStringAsync
      var results = await state.DoStringAsync("return 1 + 1");

      // test
      // 2
      Console.WriteLine(results[0]);
    }
  }
}