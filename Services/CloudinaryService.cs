using CloudinaryDotNet;
using CloudinaryDotNet.Actions;

namespace PortfolioSaaS.Services
{
    public interface ICloudinaryService
    {
        /// <summary>Upload ảnh lên Cloudinary, trả về URL công khai.</summary>
        Task<string?> UploadImageAsync(IFormFile file, string folder = "portfolio");

        /// <summary>Xoá ảnh khỏi Cloudinary theo publicId.</summary>
        Task DeleteImageAsync(string publicId);
    }

    public class CloudinaryService : ICloudinaryService
    {
        private readonly Cloudinary _cloudinary;

        public CloudinaryService(IConfiguration config)
        {
            var section = config.GetSection("Cloudinary");
            var account = new Account(
                section["CloudName"],
                section["ApiKey"],
                section["ApiSecret"]
            );
            _cloudinary = new Cloudinary(account) { Api = { Secure = true } };
        }

        public async Task<string?> UploadImageAsync(IFormFile file, string folder = "portfolio")
        {
            if (file == null || file.Length == 0) return null;

            // Kiểm tra định dạng file hợp lệ
            var allowedTypes = new[] { "image/jpeg", "image/png", "image/webp", "image/gif" };
            if (!allowedTypes.Contains(file.ContentType.ToLower()))
                throw new InvalidOperationException("Chỉ chấp nhận file ảnh JPG, PNG, WEBP hoặc GIF.");

            // Giới hạn 5 MB
            if (file.Length > 5 * 1024 * 1024)
                throw new InvalidOperationException("File ảnh không được vượt quá 5 MB.");

            await using var stream = file.OpenReadStream();

            var uploadParams = new ImageUploadParams
            {
                File = new FileDescription(file.FileName, stream),
                Folder = folder,
                // Tự động tối ưu chất lượng, resize nếu quá lớn
                Transformation = new Transformation()
                    .Width(800).Height(800)
                    .Crop("limit")
                    .Quality("auto")
                    .FetchFormat("auto"),
                UseFilename = false,
                UniqueFilename = true,
                Overwrite = false,
            };

            var result = await _cloudinary.UploadAsync(uploadParams);

            if (result.Error != null)
                throw new InvalidOperationException($"Cloudinary upload lỗi: {result.Error.Message}");

            return result.SecureUrl.ToString();
        }

        public async Task DeleteImageAsync(string publicId)
        {
            if (string.IsNullOrEmpty(publicId)) return;

            var deleteParams = new DeletionParams(publicId);
            await _cloudinary.DestroyAsync(deleteParams);
        }

        /// <summary>Trích xuất publicId từ Cloudinary URL.</summary>
        public static string? ExtractPublicId(string? url)
        {
            if (string.IsNullOrEmpty(url)) return null;

            // VD: https://res.cloudinary.com/cloud/image/upload/v123/portfolio/abc.jpg
            // → portfolio/abc
            try
            {
                var uri = new Uri(url);
                var segments = uri.AbsolutePath.Split('/');
                // Tìm "upload" hoặc "fetch" rồi lấy từ index sau version
                var uploadIdx = Array.IndexOf(segments, "upload");
                if (uploadIdx < 0) return null;

                // Bỏ qua version segment (vXXX)
                var afterUpload = segments.Skip(uploadIdx + 1).ToArray();
                if (afterUpload.Length > 0 && afterUpload[0].StartsWith("v"))
                    afterUpload = afterUpload.Skip(1).ToArray();

                var publicIdWithExt = string.Join("/", afterUpload);
                // Bỏ extension
                var dotIdx = publicIdWithExt.LastIndexOf('.');
                return dotIdx >= 0 ? publicIdWithExt[..dotIdx] : publicIdWithExt;
            }
            catch
            {
                return null;
            }
        }
    }
}
