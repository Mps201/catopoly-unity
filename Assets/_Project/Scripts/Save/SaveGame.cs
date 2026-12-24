using System;
using System.Collections.Generic;
using Catopoly.Data.Enums;

namespace Catopoly.Data.Save
{
    public enum SavedObjectKind { Conveyor, Machine, Box }

    [Serializable]
    public class SavedObject
    {
        public SavedObjectKind kind;
        public int x;
        public int y;
        public int direction;
        public List<ResourceType> resources = new();
    }

    [Serializable]
    public class SavedCat
    {
        public int id;
        public int specialization;
        public int action;
        public int inputResource;
        public int product;
        public bool hasSource;
        public int sourceX;
        public int sourceY;
        public bool hasDestination;
        public int destX;
        public int destY;
    }

    [Serializable]
    public class SaveGame
    {
        public int version = 1;
        public List<SavedObject> objects = new();
        public List<SavedCat> cats = new();
    }
}