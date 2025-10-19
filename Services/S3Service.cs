using Amazon;
using Amazon.S3;
using Amazon.S3.Model;

namespace ReturnBud.Services
{
    public static class S3Service
    {
        private static readonly string _bucketName = "app-assets-collection-5210";
        private static readonly IAmazonS3 _s3Client = new AmazonS3Client(RegionEndpoint.GetBySystemName("us-east-1"));

        public static async Task<List<string>> TestConnectionAsync()
        {
            List<string> list = new List<string>();
            try
            {
                var buckets = await _s3Client.ListBucketsAsync();
                Console.WriteLine("Buckets in account:");
                foreach (var b in buckets.Buckets)
                    list.Add(b.BucketName);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to list {ex.Message}");
            }
            return list;
        }

        public static async Task UploadFileAsync(string key, Stream stream)
        {
            //using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            var request = new PutObjectRequest
            {
                BucketName = _bucketName,
                Key = key,
                InputStream = stream
            };
            await _s3Client.PutObjectAsync(request);
        }

        public static async Task<Stream> DownloadFileAsync(string key)
        {
            var response = await _s3Client.GetObjectAsync(_bucketName, key);
            var memoryStream = new MemoryStream();
            await response.ResponseStream.CopyToAsync(memoryStream);
            memoryStream.Position = 0;
            return memoryStream;
        }

        public static async Task<List<string>> ListFilesAsync()
        {
            var keys = new List<string>();
            try
            {
                var request = new ListObjectsV2Request { BucketName = "app-assets-collection-5210" };
                var response = await _s3Client.ListObjectsV2Async(request);
                foreach (var obj in response.S3Objects)
                    keys.Add(obj.Key);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return keys;
        }

        public static async Task DeleteFileAsync(string key)
        {
            await _s3Client.DeleteObjectAsync(_bucketName, key);
        }
    }

}
