using System;
using UnityEngine;



public interface IOnTick
{
    void OnTick();
}
public interface IProductionSpeedBuff
{
    void ProductionSpeedBuff(ref float buff);
}
public interface IOutputBuff
{
    void OutputBuff(int buff);
}
public interface IInputNerf
{
    void InputNerf(float nerf);
}
public interface IUpgrade 
{
    void Upgrade();
    event Action OnUpgradeButtonClicked;
}

