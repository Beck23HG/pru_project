using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public interface IMovement
    {
        void SetMovement(string movementType);
    Image Hp { get; set; }
    Image Energy { get; set; }
}
