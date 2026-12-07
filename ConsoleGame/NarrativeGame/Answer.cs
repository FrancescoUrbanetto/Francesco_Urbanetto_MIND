namespace NarrativeGame;

public class Answer {
    private string text;
    private Dialog next;

    public Answer(string text, Dialog next) {
        this.text = text;
        this.next = next;
    }

    public string GetText() {
        return text;
    }

    public Dialog GetNext() {
        return next;
    }
}
