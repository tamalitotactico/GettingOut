using UnityEngine;

public class LevelSwitch : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() { }

    // Update is called once per frame
    void Update() { }

    public void SwitchLevel()
    {
        // Lógica para cambiar de nivel
        GameManager.Instance.SwitchLevel();
        Debug.Log("Nivel cambiado");
    }
}
