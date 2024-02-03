using GH_IO.Serialization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using GH_IO.Serialization;
using System.Threading.Tasks;
using GH_IO.Types;
using System.Drawing;
using System.IO;
using System.Xml;

namespace ComaTool
{
    public class Custompath : GH_IReader
    {
        public GH_Archive Archive => throw new NotImplementedException();

        public string ArchiveLocation => throw new NotImplementedException();

        public string Name => throw new NotImplementedException();

        public int Index => throw new NotImplementedException();

        public int ItemCount => throw new NotImplementedException();

        public List<GH_Item> Items => throw new NotImplementedException();

        public int ChunkCount => throw new NotImplementedException();

        public List<GH_IChunk> Chunks => throw new NotImplementedException();

        public void AddMessage(string m, GH_Message_Type t)
        {
            throw new NotImplementedException();
        }

        public bool ChunkExists(string name)
        {
            throw new NotImplementedException();
        }

        public bool ChunkExists(string name, int index)
        {
            throw new NotImplementedException();
        }

        public GH_IReader FindChunk(string name)
        {
            throw new NotImplementedException();
        }

        public GH_IReader FindChunk(string name, int index)
        {
            throw new NotImplementedException();
        }

        public GH_Item FindItem(string name)
        {
            throw new NotImplementedException();
        }

        public GH_Item FindItem(string name, int index)
        {
            throw new NotImplementedException();
        }

        public bool GetBoolean(string item_name)
        {
            throw new NotImplementedException();
        }

        public bool GetBoolean(string item_name, int item_index)
        {
            throw new NotImplementedException();
        }

        public GH_BoundingBox GetBoundingBox(string item_name)
        {
            throw new NotImplementedException();
        }

        public GH_BoundingBox GetBoundingBox(string item_name, int item_index)
        {
            throw new NotImplementedException();
        }

        public byte GetByte(string item_name)
        {
            throw new NotImplementedException();
        }

        public byte GetByte(string item_name, int item_index)
        {
            throw new NotImplementedException();
        }

        public byte[] GetByteArray(string item_name)
        {
            throw new NotImplementedException();
        }

        public byte[] GetByteArray(string item_name, int item_index)
        {
            throw new NotImplementedException();
        }

        public DateTime GetDate(string item_name)
        {
            throw new NotImplementedException();
        }

        public DateTime GetDate(string item_name, int item_index)
        {
            throw new NotImplementedException();
        }

        public decimal GetDecimal(string item_name)
        {
            throw new NotImplementedException();
        }

        public decimal GetDecimal(string item_name, int item_index)
        {
            throw new NotImplementedException();
        }

        public double GetDouble(string item_name)
        {
            throw new NotImplementedException();
        }

        public double GetDouble(string item_name, int item_index)
        {
            throw new NotImplementedException();
        }

        public double[] GetDoubleArray(string item_name)
        {
            throw new NotImplementedException();
        }

        public double[] GetDoubleArray(string item_name, int item_index)
        {
            throw new NotImplementedException();
        }

        public Bitmap GetDrawingBitmap(string item_name)
        {
            throw new NotImplementedException();
        }

        public Bitmap GetDrawingBitmap(string item_name, int item_index)
        {
            throw new NotImplementedException();
        }

        public Color GetDrawingColor(string item_name)
        {
            throw new NotImplementedException();
        }

        public Color GetDrawingColor(string item_name, int item_index)
        {
            throw new NotImplementedException();
        }

        public Point GetDrawingPoint(string item_name)
        {
            throw new NotImplementedException();
        }

        public Point GetDrawingPoint(string item_name, int item_index)
        {
            throw new NotImplementedException();
        }

        public PointF GetDrawingPointF(string item_name)
        {
            throw new NotImplementedException();
        }

        public PointF GetDrawingPointF(string item_name, int item_index)
        {
            throw new NotImplementedException();
        }

        public Rectangle GetDrawingRectangle(string item_name)
        {
            throw new NotImplementedException();
        }

        public Rectangle GetDrawingRectangle(string item_name, int item_index)
        {
            throw new NotImplementedException();
        }

        public RectangleF GetDrawingRectangleF(string item_name)
        {
            throw new NotImplementedException();
        }

        public RectangleF GetDrawingRectangleF(string item_name, int item_index)
        {
            throw new NotImplementedException();
        }

        public Size GetDrawingSize(string item_name)
        {
            throw new NotImplementedException();
        }

        public Size GetDrawingSize(string item_name, int item_index)
        {
            throw new NotImplementedException();
        }

        public SizeF GetDrawingSizeF(string item_name)
        {
            throw new NotImplementedException();
        }

        public SizeF GetDrawingSizeF(string item_name, int item_index)
        {
            throw new NotImplementedException();
        }

        public Guid GetGuid(string item_name)
        {
            throw new NotImplementedException();
        }

        public Guid GetGuid(string item_name, int item_index)
        {
            throw new NotImplementedException();
        }

        public int GetInt32(string item_name)
        {
            throw new NotImplementedException();
        }

        public int GetInt32(string item_name, int item_index)
        {
            throw new NotImplementedException();
        }

        public long GetInt64(string item_name)
        {
            throw new NotImplementedException();
        }

        public long GetInt64(string item_name, int item_index)
        {
            throw new NotImplementedException();
        }

        public GH_Interval1D GetInterval1D(string item_name)
        {
            throw new NotImplementedException();
        }

        public GH_Interval1D GetInterval1D(string item_name, int item_index)
        {
            throw new NotImplementedException();
        }

        public GH_Interval2D GetInterval2D(string item_name)
        {
            throw new NotImplementedException();
        }

        public GH_Interval2D GetInterval2D(string item_name, int item_index)
        {
            throw new NotImplementedException();
        }

        public GH_Line GetLine(string item_name)
        {
            throw new NotImplementedException();
        }

        public GH_Line GetLine(string item_name, int item_index)
        {
            throw new NotImplementedException();
        }

        public string[] GetPath(string item_name, string basePath)
        {
            throw new NotImplementedException();
        }

        public string[] GetPath(string item_name, int item_index, string basePath)
        {
            throw new NotImplementedException();
        }

        public GH_Plane GetPlane(string item_name)
        {
            throw new NotImplementedException();
        }

        public GH_Plane GetPlane(string item_name, int item_index)
        {
            throw new NotImplementedException();
        }

        public GH_Point2D GetPoint2D(string item_name)
        {
            throw new NotImplementedException();
        }

        public GH_Point2D GetPoint2D(string item_name, int item_index)
        {
            throw new NotImplementedException();
        }

        public GH_Point3D GetPoint3D(string item_name)
        {
            throw new NotImplementedException();
        }

        public GH_Point3D GetPoint3D(string item_name, int item_index)
        {
            throw new NotImplementedException();
        }

        public GH_Point4D GetPoint4D(string item_name)
        {
            throw new NotImplementedException();
        }

        public GH_Point4D GetPoint4D(string item_name, int item_index)
        {
            throw new NotImplementedException();
        }

        public float GetSingle(string item_name)
        {
            throw new NotImplementedException();
        }

        public float GetSingle(string item_name, int item_index)
        {
            throw new NotImplementedException();
        }

        public string GetString(string item_name)
        {
            throw new NotImplementedException();
        }

        public string GetString(string item_name, int item_index)
        {
            throw new NotImplementedException();
        }

        public GH_Version GetVersion(string item_name)
        {
            throw new NotImplementedException();
        }

        public GH_Version GetVersion(string item_name, int item_index)
        {
            throw new NotImplementedException();
        }

        public bool ItemExists(string name)
        {
            throw new NotImplementedException();
        }

        public bool ItemExists(string name, int index)
        {
            throw new NotImplementedException();
        }

        public void Read(BinaryReader reader)
        {
            throw new NotImplementedException();
        }

        public void Read(XmlNode node)
        {
            throw new NotImplementedException();
        }

        public bool TryGetBoolean(string item_name, ref bool value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetBoolean(string item_name, int item_index, ref bool value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetBoundingBox(string item_name, ref GH_BoundingBox value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetBoundingBox(string item_name, int item_index, ref GH_BoundingBox value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetByte(string item_name, ref byte value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetByte(string item_name, int item_index, ref byte value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetDate(string item_name, ref DateTime value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetDate(string item_name, int item_index, ref DateTime value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetDecimal(string item_name, ref decimal value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetDecimal(string item_name, int item_index, ref decimal value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetDouble(string item_name, ref double value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetDouble(string item_name, int item_index, ref double value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetDrawingColor(string item_name, ref Color value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetDrawingColor(string item_name, int item_index, ref Color value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetDrawingPoint(string item_name, ref Point value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetDrawingPoint(string item_name, int item_index, ref Point value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetDrawingPointF(string item_name, ref PointF value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetDrawingPointF(string item_name, int item_index, ref PointF value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetDrawingRectangle(string item_name, ref Rectangle value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetDrawingRectangle(string item_name, int item_index, ref Rectangle value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetDrawingRectangleF(string item_name, ref RectangleF value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetDrawingRectangleF(string item_name, int item_index, ref RectangleF value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetDrawingSize(string item_name, ref Size value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetDrawingSize(string item_name, int item_index, ref Size value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetDrawingSizeF(string item_name, ref SizeF value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetDrawingSizeF(string item_name, int item_index, ref SizeF value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetGuid(string item_name, ref Guid value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetGuid(string item_name, int item_index, ref Guid value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetInt32(string item_name, ref int value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetInt32(string item_name, int item_index, ref int value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetInt64(string item_name, ref long value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetInt64(string item_name, int item_index, ref long value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetInterval1D(string item_name, ref GH_Interval1D value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetInterval1D(string item_name, int item_index, ref GH_Interval1D value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetInterval2D(string item_name, ref GH_Interval2D value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetInterval2D(string item_name, int item_index, ref GH_Interval2D value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetLine(string item_name, ref GH_Line value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetLine(string item_name, int item_index, ref GH_Line value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetPlane(string item_name, ref GH_Plane value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetPlane(string item_name, int item_index, ref GH_Plane value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetPoint2D(string item_name, ref GH_Point2D value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetPoint2D(string item_name, int item_index, ref GH_Point2D value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetPoint3D(string item_name, ref GH_Point3D value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetPoint3D(string item_name, int item_index, ref GH_Point3D value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetPoint4D(string item_name, ref GH_Point4D value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetPoint4D(string item_name, int item_index, ref GH_Point4D value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetSingle(string item_name, ref float value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetSingle(string item_name, int item_index, ref float value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetString(string item_name, ref string value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetString(string item_name, int item_index, ref string value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetVersion(string item_name, ref GH_Version value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetVersion(string item_name, int item_index, ref GH_Version value)
        {
            throw new NotImplementedException();
        }

        public void Write(BinaryWriter writer)
        {
            throw new NotImplementedException();
        }

        public void Write(XmlWriter writer)
        {
            throw new NotImplementedException();
        }
    }
}
