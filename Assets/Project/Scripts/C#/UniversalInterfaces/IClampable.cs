using System;
using UnityEngine;

public interface IClampable
{
    /// <summary>
    /// It should ensure that after the call and before the fields are modified (if at all), the implementation cannot break the game state on its side during processing.
    /// </summary>
    /// <returns>Was there a change?</returns>
    public bool Clamp();
}
