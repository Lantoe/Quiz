using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;

namespace wrestlingApp
{
    class Serializer
    {
        public static bool SerializePLayer(Player objectToSerialize)
        {
            try
            {
                Stream stream = File.Open("SerializedPLayer.bin", FileMode.Create);
                BinaryFormatter bFormatter = new BinaryFormatter();
                bFormatter.Serialize(stream, objectToSerialize);
                stream.Close();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public static Player DeserializePlayer()
        {
            try
            {
                Stream stream = File.Open("SerializedPlayer.bin", FileMode.Open);
                BinaryFormatter bFormatter = new BinaryFormatter();
                Player objectDeSerialized = (Player)bFormatter.Deserialize(stream);
                stream.Close();

                return objectDeSerialized;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
