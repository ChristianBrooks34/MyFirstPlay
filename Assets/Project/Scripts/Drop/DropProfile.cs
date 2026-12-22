using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Drop")]
public class DropProfile : BaseProfile<DropData>
{
    public GameObject DropPrefab;
}

[Serializable]
public class DropData : BaseData
{
        public BaseSoundType PickubSound;
}


