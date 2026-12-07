using System;
using UnityEngine;

//Create an interface for the object created by the factory
public interface IFactoryObject<T> where T : struct, Enum
{

    public void Deactivate();
}