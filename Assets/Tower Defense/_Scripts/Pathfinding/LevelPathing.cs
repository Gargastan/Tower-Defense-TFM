using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class LevelPathing : Singleton<LevelPathing>
{
    [SerializeField] private Path[] _paths;

    public int PathCount => _paths.Length;
    public Path GetPath(int index) => _paths[index];

}
