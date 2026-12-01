// Second Opinion - starts the game in any scene: creates the "Second Opinion" object with Game.
// The editor script also makes Assets/Scenes/Main.unity, but even an empty scene works.
using UnityEngine;

namespace SecondOpinion
{
    public static class Bootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Start()
        {
            if (Game.I != null) return;
            GameObject go = new GameObject("Second Opinion");
            go.AddComponent<Game>();
        }
    }
}
