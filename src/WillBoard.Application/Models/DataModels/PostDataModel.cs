using System;
using System.Collections.Generic;
using WillBoard.Core.Entities;
using WillBoard.Core.Enums;
using WillBoard.Core.Utilities;

namespace WillBoard.Application.Models.DataModels
{
    public class PostDataModel
    {
        public string BoardId { get; set; }
        public int PostId { get; set; }

        public int? ThreadId { get; set; }

        public DateTime Creation { get; set; }
        public DateTime CreationLocal { get; set; }

        public string Subject { get; set; }
        public string Email { get; set; }
        public string Name { get; set; }
        public string Message { get; set; }

        public bool File { get; set; }
        public bool? FileSpoiler { get; set; }
        public bool? FileDeleted { get; set; }
        public string FileNameOriginal { get; set; }
        public string FileName { get; set; }
        public string FileMimeType { get; set; }
        public string FileHash { get; set; }
        public long? FileSize { get; set; }
        public int? FileWidth { get; set; }
        public int? FileHeight { get; set; }
        public double? FileDuration { get; set; }

        public bool FilePreview { get; set; }
        public string FilePreviewName { get; set; }
        public int? FilePreviewWidth { get; set; }
        public int? FilePreviewHeight { get; set; }

        public IpVersion? IpVersion { get; set; }
        public UInt128? IpNumber { get; set; }

        public string Country { get; set; }
        public string UserAgent { get; set; }

        public string UserId { get; set; }

        public bool Sage { get; set; }
        public bool? Pin { get; set; }
        public bool? ReplyLock { get; set; }
        public bool? BumpLock { get; set; }
        public DateTime? Excessive { get; set; }

        public bool? ForceUserId { get; set; }
        public bool? ForceCountry { get; set; }

        public int? ReplyCount { get; set; }

        public IEnumerable<PostMention> IncomingPostMentionCollection { get; set; }
        public IEnumerable<PostMention> OutcomingPostMentionCollection { get; set; }

        public PostDataModel(Post post, Core.Entities.Board board, bool inspection = false)
        {
            BoardId = post.BoardId;
            PostId = post.PostId;
            ThreadId = post.ThreadId;

            Creation = post.Creation;
            CreationLocal = post.CreationLocal;

            Subject = post.Subject;
            Name = string.IsNullOrEmpty(post.Name) == true ? board.Anonymous : post.Name;
            Email = post.Email;
            Message = post.MessageDynamic;

            File = post.File;
            FileSpoiler = post.File == true ? post.FileSpoiler : null;
            FileDeleted = post.File == true ? post.FileDeleted : null;
            FileNameOriginal = post.File == true ? post.FileNameOriginal : null;
            FileName = post.File == true ? post.FileName : null;
            FileMimeType = post.File == true ? post.FileMimeType : null;
            FileHash = post.File == true ? FileHashUtility.SerializeMd5(post.FileHash) : null;
            FileSize = post.File == true ? post.FileSize : null;
            FileWidth = post.File == true ? post.FileWidth : null;
            FileHeight = post.File == true ? post.FileHeight : null;
            FileDuration = post.File == true ? post.FileDuration : null;

            FilePreview = post.FilePreview;
            FilePreviewName = post.FilePreview == true ? post.FilePreviewName : null;
            FilePreviewWidth = post.FilePreview == true ? post.FilePreviewWidth : null;
            FilePreviewHeight = post.FilePreview == true ? post.FilePreviewHeight : null;

            IpVersion = inspection == true ? post.IpVersion : null;
            IpNumber = inspection == true ? post.IpNumber : null;
            UserAgent = inspection == true ? post.UserAgent : null;

            Country = board.CountryRequirement == true || post.ForceCountry == true ? post.Country : null;
            UserId = board.UserIdRequirement == true || post.ForceUserId == true ? post.UserId : null;

            Sage = post.Sage;
            Pin = post.IsThread() == true ? post.Pin : null;
            ReplyLock = post.IsThread() == true ? post.ReplyLock : null;
            BumpLock = post.IsThread() == true ? post.BumpLock : null;
            Excessive = post.IsThread() == true ? post.Excessive : null;

            ForceUserId = post.IsThread() == true ? post.ForceUserId : null;
            ForceCountry = post.IsThread() == true ? post.ForceCountry : null;

            ReplyCount = post.IsThread() == true ? post.ReplyCount : null;

            IncomingPostMentionCollection = post.IncomingPostMentionCollection;
            OutcomingPostMentionCollection = post.OutcomingPostMentionCollection;
        }
    }
}
