using UnityEngine;
using TMPro; // Thư viện cho TextMeshPro
using UnityEngine.UI; // Thư viện cho UI Button

public class MenuManager : MonoBehaviour
{
    public TextMeshProUGUI storyText;  // TextMeshPro để hiển thị câu chuyện
    public TextMeshProUGUI guideText;  // TextMeshPro để hiển thị hướng dẫn
    public Button showStoryButton;     // Nút bấm để hiển thị câu chuyện
    public Button guideButton;         // Nút bấm để hiển thị hướng dẫn
    public Button exitButton;          // Nút bấm để thoát khỏi hiển thị

    void Start()
    {
        // Ẩn cả text câu chuyện, hướng dẫn, và nút Exit khi bắt đầu game
       

        // Gán sự kiện cho nút Show Story
        showStoryButton.onClick.AddListener(ShowStory);

        // Gán sự kiện cho nút Guide
        guideButton.onClick.AddListener(ShowGuide);

        // Gán sự kiện cho nút Exit
        exitButton.onClick.AddListener(HideText);
    }

    // Hàm để hiển thị câu chuyện
    void ShowStory()
    {
        // Hiển thị câu chuyện và nút Exit, ẩn hướng dẫn nếu có
        storyText.gameObject.SetActive(true);
        guideText.gameObject.SetActive(false);
        exitButton.gameObject.SetActive(true);

        // Vô hiệu hóa các nút hiển thị câu chuyện và hướng dẫn
        showStoryButton.interactable = false;
        guideButton.interactable = false;
    }

    // Hàm để hiển thị hướng dẫn
    void ShowGuide()
    {
        // Hiển thị hướng dẫn và nút Exit, ẩn câu chuyện nếu có
        guideText.gameObject.SetActive(true);
        storyText.gameObject.SetActive(false);
        exitButton.gameObject.SetActive(true);

        // Vô hiệu hóa các nút hiển thị câu chuyện và hướng dẫn
        showStoryButton.interactable = false;
        guideButton.interactable = false;
    }

    // Hàm để ẩn cả câu chuyện và hướng dẫn
    void HideText()
    {
        // Ẩn cả câu chuyện, hướng dẫn và nút Exit
        storyText.gameObject.SetActive(false);
        guideText.gameObject.SetActive(false);
        exitButton.gameObject.SetActive(false);

        // Kích hoạt lại nút Show Story và Guide
        showStoryButton.interactable = true;
        guideButton.interactable = true;
    }
}