using System;
using System.Collections.Generic;
using System.Text;

namespace CoureProject_Recordings
{
    public class RecordDisplay
    {
        public int Id { get; set; }
        public string DeviceName { get; set; }
        public string UserName { get; set; }
        public DateTime RecordStartTime { get; set; }
        public DateTime RecordEndTime { get; set; }
        public string RecordFilePath { get; set; }
    }
}
