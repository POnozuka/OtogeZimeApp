namespace TFP
{
    public class ObjectEntity
    {
        public float startTime;
        public float vanishTime;
        public int lane;
        public bool exploded;

        public ObjectEntity(float startTime, float vanishTime, int lane)
        {
            this.startTime = startTime;
            this.vanishTime = vanishTime;
            this.lane = lane;
            this.exploded = false;
        }
    }
}
