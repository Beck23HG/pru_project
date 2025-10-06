using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.UI;

public class StartGame : MonoBehaviour
{
    [SerializeField]
    public GameObject HealthBar1Prefab;
    [SerializeField]
    public GameObject HealthBar2Prefab;
    [SerializeField] private CameraS cameraScript;
    // Start is called before the first frame update
    void Start()
    {
        if (CharacterManager.SelectedCharacter1 != null)
        {
            GameObject character1 = Instantiate(CharacterManager.SelectedCharacter1, new Vector3(2f, 1f, 0f), Quaternion.identity);

            // Tạo và gán HealthBar cho Player 1
            GameObject healthBar1 = Instantiate(HealthBar1Prefab);

            // Kiểm tra xem character1 có triển khai IMovement không
            IMovement movement1 = character1.GetComponent<IMovement>();
            if (movement1 != null)
            {
                // Tìm Image của Hp và Energy trong HealthBar1 và gán vào các thuộc tính
                movement1.Hp = healthBar1.transform.Find("Bar/Hp").GetComponent<Image>();
                movement1.Energy = healthBar1.transform.Find("Bar/Energy").GetComponent<Image>();
            }
            cameraScript.player1 = character1.transform;
        }
        if (CharacterManager.SelectedCharacter2 != null)
        {
            GameObject character2 = Instantiate(CharacterManager.SelectedCharacter2, new Vector3(21f, 1f, 0f), Quaternion.identity);

            // Tạo và gán HealthBar cho Player 2
            GameObject healthBar2 = Instantiate(HealthBar2Prefab);

            // Kiểm tra xem character2 có triển khai IMovement không
            IMovement movement2 = character2.GetComponent<IMovement>();
            if (movement2 != null)
            {
                movement2.Hp = healthBar2.transform.Find("Bar/Hp").GetComponent<Image>();
                movement2.Energy = healthBar2.transform.Find("Bar/Energy").GetComponent<Image>();
            }
            cameraScript.player2 = character2.transform;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
