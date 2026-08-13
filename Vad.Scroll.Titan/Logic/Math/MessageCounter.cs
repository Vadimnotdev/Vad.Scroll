namespace Vad.Scroll.Titan.Logic.Math
{
    public static class MessageCounter
    {
        private static int _messageCount = 0;

        public static int GetCount()
        {
            _messageCount++;
            return _messageCount;
        }
    }
}