Serverless Image Processing Pipeline
A cloud-native, event-driven image processing system built with .NET 10 and AWS. This project demonstrates how to build a scalable, decoupled architecture to handle file uploads and asynchronous background processing.

🚀 Architecture Overview
The system follows the Fan-out pattern to ensure high availability and extensibility:

1. Producer (ASP.NET Core Web API): Receives image uploads via API Gateway.

2. Storage (Amazon S3): Stores original images with custom metadata.

3. Messaging (Amazon SNS): Publishes an "Upload Event" to a central topic.

4. Buffering (Amazon SQS): Subscribes to the SNS topic to buffer messages for processing.

5. Consumer (AWS Lambda): A dedicated worker that triggers on SQS messages to perform image analysis or manipulation.

✨ Key Features & Technical Challenges
1. Asynchronous Decoupling (SNS + SQS)
By using SNS and SQS together, the system is highly extensible. We can add new consumers (e.g., Email Notification Service, AI Rekognition Worker) by simply subscribing them to the SNS topic without modifying the Producer's code.

2. Binary Data Handling
Configured API Gateway Binary Media Types to ensure that image files are passed to the Lambda function without corruption, maintaining data integrity during transit.

3. Unicode & Metadata Management
To bypass the ASCII-only restriction of HTTP headers, I implemented a robust naming strategy:

Files are renamed to unique GUIDs for S3 storage keys.

Original filenames (including non-ASCII characters like Chinese) are preserved in S3 Object Metadata (x-amz-meta-original-name).

4. Efficient Processing
The architecture offloads heavy processing tasks from the API to background workers, significantly reducing the API response time and improving user experience.

🛠️ Tech Stack
1.Language: C# (.NET 10)

2. Framework: ASP.NET Core Minimal APIs

3. Cloud Provider: AWS (Lambda, S3, SNS, SQS, API Gateway, IAM)

4. Tools: AWS SDK for .NET, Visual Studio AWS Toolkit

📖 How to Deploy
1. S3: Create a bucket for image storage.

2. SNS: Create a standard topic named ImageUploadTopic.

3. SQS: Create a queue and subscribe it to the SNS topic. Update SQS Access Policy to allow sns:SendMessage.

4. Producer: Deploy the Web API Lambda and configure SNS_TOPIC_ARN in environment variables.

5. Consumer: Deploy the Worker Lambda and set SQS as the trigger.
