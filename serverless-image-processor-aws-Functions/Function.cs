using System.Text.Json;
using Amazon.Lambda.Core;
using Amazon.Lambda.SQSEvents;


// Assembly attribute to enable the Lambda function's JSON input to be converted into a .NET class.
[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace serverlessImageProcessorAwsFunction;

public class ImageMessage
{
    public string? Service { get; set; } 
    public string? Bucket { get; set; }
    public string? ObjectKey { get; set; }
    public long Size { get; set; }
}
public class Function
{
    /// <summary>
    /// Default constructor. This constructor is used by Lambda to construct the instance. When invoked in a Lambda environment
    /// the AWS credentials will come from the IAM role associated with the function and the AWS region will be set to the
    /// region the Lambda function is executed in.
    /// </summary>
    public Function()
    {

    }


    /// <summary>
    /// This method is called for every Lambda invocation. This method takes in an SQS event object and can be used 
    /// to respond to SQS messages.
    /// </summary>
    /// <param name="evnt">The event for the Lambda function handler to process.</param>
    /// <param name="context">The ILambdaContext that provides methods for logging and describing the Lambda environment.</param>
    /// <returns></returns>
    public async Task FunctionHandler(SQSEvent evnt, ILambdaContext context)
    {
        foreach(var record in evnt.Records)
        {
            context.Logger.LogInformation($"[SQS Worker] 收到消息 ID: {record.MessageId}");

          
            var message = JsonSerializer.Deserialize<ImageMessage>(record.Body);

            if (message != null)
            {
                context.Logger.LogInformation($"[检测到新图片] 桶: {message.Bucket}, 键: {message.ObjectKey}");

               
            }
        }
    }

    private async Task ProcessMessageAsync(SQSEvent.SQSMessage message, ILambdaContext context)
    {
        context.Logger.LogInformation($"Processed message {message.Body}");

        // TODO: Do interesting work based on the new message
        await Task.CompletedTask;
    }
}