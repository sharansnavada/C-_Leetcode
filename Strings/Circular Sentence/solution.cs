public class Solution {
    public bool IsCircularSentence(string sentence) {
        string[] strArray = sentence.Split(' ');
        char lastWordLetter = strArray[0][strArray[0].Length - 1];
        string currWord = "";

        for(int i = 1; i < strArray.Length; i++){
            currWord = strArray[i];
            if(lastWordLetter == currWord[0]) lastWordLetter = currWord[currWord.Length - 1];
            else return false;
        }

        currWord = strArray[0];

        if(currWord[0] != lastWordLetter) return false;
        return true;
    }
}
