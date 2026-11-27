using System;
using UnityEngine;

public interface IService
{
    public Type Realizes();
    public void Init(object[] toInject);
    public Type[] WhatINeed();
}
