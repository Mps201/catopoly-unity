using UnityEngine;
using Catopoly.Data.Enums;

namespace Catopoly.Data
{
    public class CatData
    {
        public int Id { get; }
        public string Name { get; }
        public CatState State { get; set; }
        public Vector3 Position { get; set; }
        public Vector3 TargetPosition { get; set; }
        public CatStats Stats { get; set; } = new CatStats();

        public CatData(int id, string name, Vector3 startPosition)
        {
            Id = id;
            Name = name;
            Position = startPosition;
            TargetPosition = startPosition;
            State = CatState.Idle;
        }
    }
}