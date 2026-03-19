<%@ WebHandler Language="C#" Class="UserImage" %>

using System;
using System.Web;
using System.IO;

public class UserImage : IHttpHandler
{
    AkshPatal.ProfileImage.WebServiceSoapClient objProfileImage = new AkshPatal.ProfileImage.WebServiceSoapClient();

    public void ProcessRequest(HttpContext context)
    {
        string EntityID = string.Empty;
        string VersionNo = string.Empty;
        if (context.Request.QueryString["ID"] != null)
        {
            string Value = Convert.ToString(context.Request.QueryString["ID"]);
            string[] SplitID = Value.Split('|');
            EntityID = SplitID[0];
            VersionNo = SplitID[1];
        }
        else
            throw new ArgumentException("No parameter specified");

        context.Response.ContentType = "image/jpeg";

        Stream strm = null;

        strm = DisplayImage(EntityID, VersionNo);

        byte[] buffer = new byte[2048];
        int byteSeq = strm.Read(buffer, 0, 2048);

        while (byteSeq > 0)
        {
            context.Response.OutputStream.Write(buffer, 0, byteSeq);
            byteSeq = strm.Read(buffer, 0, 2048);
        }
    }

    public Stream DisplayImage(string EntityID, string VersionNo)
    {
        byte[] imageData = null;
        imageData = objProfileImage.GET_UMG_PROFILE_IMAGE_DTL(EntityID, Convert.ToChar(VersionNo));
        return new MemoryStream((byte[])imageData);
    }

    public bool IsReusable
    {
        get
        {
            return false;
        }
    }

}