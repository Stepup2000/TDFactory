using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ModuleButton : MonoBehaviour
{
    [SerializeField] private GameObject _modulePrefab;
    [SerializeField] private DraggableModule _draggablePrefab;

    /// <summary>
    /// Creates a new draggable module instance using the specified prefabs.
    /// </summary>
    public void CreateModuleDraggable()
    {
        if (_modulePrefab != null)
        {
            TowerBuilder.Instance.CreateNewDraggable(_modulePrefab, _draggablePrefab);
        }
    }

    public void UpdateTowerPreview()
    {
        if (_modulePrefab != null)
        {
            TowerBuilder.Instance.UpdateTowerPreview(_modulePrefab);
        }
    }

}
