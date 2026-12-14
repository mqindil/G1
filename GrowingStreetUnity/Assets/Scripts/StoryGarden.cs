using UnityEngine;
using System.Collections;
namespace GrowingStreet
{
    public sealed partial class GardenGame
    {
        void SyncProps() {}
        IEnumerator GardenStory(TaskId step)
        {
            if(step==TaskId.Garden) Checkpoint(step);
            yield break;
        }
    }
}
