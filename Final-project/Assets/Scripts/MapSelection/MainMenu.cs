using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField]
    GameObject mainMenuCanvas;
    [SerializeField]
    GameObject selectCharacterCanvas;

    [SerializeField]
    Button playButton;
    [SerializeField]
    Button instructButton;
    [SerializeField]
    Button quitButton;

    private Button[] buttons;
    private int currentButtonIndex = 0;
    private bool isKeyboardInputActive = false;

    void Start()
    {
        // Khởi tạo mảng các nút và thiết lập nút đầu tiên được chọn
        buttons = new Button[] { playButton, instructButton, quitButton };
        HighlightButton(currentButtonIndex);
    }

    void Update()
    {
        // Kiểm tra phím di chuyển lên
        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
        {
            isKeyboardInputActive = true;
            currentButtonIndex = (currentButtonIndex - 1 + buttons.Length) % buttons.Length;
            HighlightButton(currentButtonIndex);
        }

        // Kiểm tra phím di chuyển xuống
        if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
        {
            isKeyboardInputActive = true;
            currentButtonIndex = (currentButtonIndex + 1) % buttons.Length;
            HighlightButton(currentButtonIndex);
        }

        // Xác nhận lựa chọn bằng phím Enter hoặc Space
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
        {
            buttons[currentButtonIndex].onClick.Invoke();
        }
    }
    // Hàm được gọi khi nhấn nút PLAY
    public void OnPlayButtonPressed()
    {
        var characterScreen = FindObjectOfType<CharacterSelectScreen>();
        if (characterScreen != null)
        {
            characterScreen.ResetSelection(); // Reset dữ liệu lựa chọn nhân vật nếu có
        }

        mainMenuCanvas.SetActive(false);
        selectCharacterCanvas.SetActive(true);
    }

    // Hàm được gọi khi nhấn nút QUIT
    public void OnQuitButtonPressed()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // Dừng chạy trong chế độ Editor
#endif
    }

    // Hàm để highlight nút hiện tại
    private void HighlightButton(int index)
    {
        // Chỉ chọn nút mới nếu sử dụng bàn phím
        if (isKeyboardInputActive)
        {
            buttons[index].Select();
        }
    }

    // Hàm để reset khi sử dụng chuột
    public void OnMouseOverButton(Button button)
    {
        isKeyboardInputActive = false;
        button.Select();
    }
}
