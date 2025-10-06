using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;


public class MapInstructions : MonoBehaviour
{
    [SerializeField]
    private GameObject tutorialPanel;  // Panel hướng dẫn sẽ hiện ra khi vào map

    [SerializeField]
    private GameObject instructionImage1;
    [SerializeField]
    private GameObject instructionImage2; // Hình ảnh hướng dẫn sẽ hiển thị sau khi ẩn panel
    [SerializeField]
    private GameObject ready;
    [SerializeField]
    private GameObject go;
    void Start()
    {
        // Hiển thị hướng dẫn khi vào scene map
        StartCoroutine(ShowInstructions());
    }

    IEnumerator ShowInstructions()
    {
        tutorialPanel.SetActive(true); // Hiển thị panel hướng dẫn
        Time.timeScale = 0f;           // Tạm dừng game

        yield return new WaitForSecondsRealtime(3); // Chờ 5 giây thực tế

        tutorialPanel.SetActive(false); // Ẩn panel hướng dẫn
        ready.gameObject.SetActive(true);
        yield return new WaitForSecondsRealtime(1);
        ready.gameObject.SetActive(false);

        // Hiển thị "Go" trong 1 giây
        go.gameObject.SetActive(true);
        yield return new WaitForSecondsRealtime(1);
        go.gameObject.SetActive(false);
        Time.timeScale = 1f;            // Tiếp tục game
    }

    void Update()
    {
        // Kiểm tra nếu người chơi nhấn nút để ẩn hình ảnh hướng dẫn
        if (Input.GetKeyDown(KeyCode.E)) // Hoặc bạn có thể sử dụng một phím khác
        {
            instructionImage1.SetActive(false); // Ẩn hình ảnh hướng dẫn
        }
        if (Input.GetKeyDown(KeyCode.F)) // Hoặc bạn có thể sử dụng một phím khác
        {
            instructionImage1.SetActive(true); // Ẩn hình ảnh hướng dẫn
        }
        if (Input.GetKeyDown(KeyCode.Keypad0)) // Hoặc bạn có thể sử dụng một phím khác
        {
            instructionImage2.SetActive(false); // Ẩn hình ảnh hướng dẫn
        }
        if (Input.GetKeyDown(KeyCode.Keypad6)) // Hoặc bạn có thể sử dụng một phím khác
        {
            instructionImage2.SetActive(true); // Ẩn hình ảnh hướng dẫn
        }
    }
}
