using System.Text.Json;
using Amazon.S3;
using Amazon.S3.Transfer;
using Amazon.SimpleNotificationService;
using Amazon.SQS;
using Amazon.SQS.Model;
using Microsoft.AspNetCore.Mvc;

namespace Controllers;

[ApiController]
[Route("[controller]")]

public class FileTaskController : ControllerBase
{
    private readonly IAmazonSQS _sqsClient;
    private readonly IAmazonS3 _s3Client;
    private readonly string _queueUrl;
    private readonly string _bucketName;
    private readonly IAmazonSimpleNotificationService _SnsClient;
    private readonly string _snsTopicArn;

    public FileTaskController(IAmazonSQS sqsClient,IConfiguration configuration, IAmazonS3 s3Client, IAmazonSimpleNotificationService snsClient)
    {
        _sqsClient=sqsClient;
        _s3Client = s3Client;
        _SnsClient = snsClient;
        _queueUrl=configuration["QueueUrl"] ?? throw new ArgumentNullException("QueueUrl configuration is missing");
        _bucketName = configuration["BUCKET_NAME"]?? throw new ArgumentNullException("BUCKET_NAME configuration is missing");
        _snsTopicArn = configuration["SNS_TOPIC_ARN"]??throw new ArgumentNullException("SNS_TOPIC_ARN configuration is missing");
    }


    [HttpPost("process_sns")]
    public async Task<IActionResult> ProcessFileSns(IFormFile file)
    {

        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new { error = "No file uploaded" });
            }

            string fileName = $"{Guid.NewGuid()}_{file.FileName}";
            //1 .upload image to s3
            using (var stream = file.OpenReadStream())
            {
                var fileTransferUtility = new TransferUtility(_s3Client);
                var uploadRequest = new TransferUtilityUploadRequest
                {
                    InputStream = stream,
                    BucketName = _bucketName,
                    Key = fileName,
                    ContentType = file.ContentType,
                    AutoCloseStream = true
                };


                uploadRequest.Metadata.Add("x-amz-meta-original-name", file.FileName);


                await fileTransferUtility.UploadAsync(uploadRequest);


            }
            //2. push message to sns
            var messagePayload = new
            {
                Service = "ImageUploadProcessor_SNS",
                Bucket = _bucketName,
                ObjectKey = fileName,
                Size = file.Length,
                Timestamp = DateTime.UtcNow
            };
            var publishRequest = new Amazon.SimpleNotificationService.Model.PublishRequest
            {
                TopicArn = _snsTopicArn,
                Message = JsonSerializer.Serialize(messagePayload),
                Subject = "New Image Uploaded"
            };
            await _SnsClient.PublishAsync(publishRequest);
            return Ok(new { status = "Success", Message = "Job pushed to SNS", file = fileName });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }

    }


    [HttpPost("process")]
    public async Task<IActionResult> ProcessFile(IFormFile file)
    {

        try{
            if (file == null||file.Length==0) 
            {
                return BadRequest(new { error = "No file uploaded" });
            }

            string fileName = $"{Guid.NewGuid()}_{file.FileName}";
            //1 .upload image to s3
            using (var stream = file.OpenReadStream())
            {
                var fileTransferUtility = new TransferUtility(_s3Client);
                var uploadRequest = new TransferUtilityUploadRequest
                {
                    InputStream = stream,
                    BucketName = _bucketName,
                    Key = fileName,
                    ContentType = file.ContentType,
                    AutoCloseStream = true
                };

        
                uploadRequest.Metadata.Add("x-amz-meta-original-name", file.FileName);

                
                await fileTransferUtility.UploadAsync(uploadRequest);

       
            }
            //2. push message to sqs
            var messagePayload = new
            {
                Service = "ImageUploadProcessor",
                Bucket =_bucketName,
                ObjectKey = fileName,
                Size=file.Length,
                Timestamp = DateTime.UtcNow
            };
            var sendRequest = new SendMessageRequest
            {
                QueueUrl = _queueUrl,
                MessageBody = JsonSerializer.Serialize(messagePayload)
            };
        
            await _sqsClient.SendMessageAsync(sendRequest);
            return Ok(new { status = "Success", Message = "Job pushed to SQS",file=fileName });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }

    }
}