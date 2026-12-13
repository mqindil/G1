namespace GrowingStreet
{
    // Three plans per trip. At break the child eats only what they asked for.
    // Play the second trip with a different appetite and a different packing order.
    sealed class LunchRound
    {
        public readonly struct Plan
        {
            public readonly int Count;
            public readonly bool Bag;
            public Plan(int count, bool bag) { Count=count; Bag=bag; }
        }
        public int Trip { get; private set; }
        public int Need => Trip==0 ? 2 : 1;
        public int Selection { get; private set; } = -1;
        public bool AtBreak { get; private set; }
        public Plan Packed => Option(Selection);
        public int Left => AtBreak ? Packed.Count-Need : 0;
        public bool Clean => AtBreak && Left==0 && !Packed.Bag;
        public bool Complete => Clean && Trip==1;

        public Plan Option(int slot)
        {
            int order=(slot+2+Trip*2)%3;
            return order switch
            {
                0 => new Plan(Need,false),
                1 => Trip==0 ? new Plan(Need+1,false) : new Plan(Need,true),
                _ => new Plan(Need+1,true)
            };
        }
        public void Choose(int slot)
        {
            if(!AtBreak && slot>=0 && slot<3) Selection=slot;
        }
        public void Open()
        {
            if(Selection>=0) AtBreak=true;
        }
        public void Next()
        {
            if(!AtBreak || Complete) return;
            if(Clean) Trip++;
            Selection=-1;
            AtBreak=false;
        }
    }
}
