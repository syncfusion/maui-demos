using Azure;
using Azure.AI.OpenAI;
using Microsoft.Extensions.AI;
using Microsoft.Maui.Controls.Shapes;
using OpenAI.Images;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace SampleBrowser.Maui.RichTextEditor.Samples.RichTextEditor.AIAssistant
{
    /// <summary>
    /// AI service that wraps the <see cref="AzureBaseService"/> to send a user prompt
    /// along with an additional AI prompt and return the response text.
    /// </summary>
    public class AIService : AzureBaseService
    {

        /// <summary>
        ///
        /// </summary>
        internal async Task<string> GetResultsFromAI(string userPrompt)
        {
            if (IsCredentialValid && Client != null)
            {
                try
                {
                    var chatresponse = await Client.GetResponseAsync(userPrompt);
                    return chatresponse.ToString();
                }
                catch
                {
                    return "Please connect to your preferred AI service for real-time queries.";
                }
            }
            else
            {
                return "Please connect to your preferred AI service for real-time queries.";
            }
        }
    }

    public abstract class AzureBaseService
    {
        #region Fields

        /// <summary>
        /// The EndPoint
        /// </summary>
        internal const string endpoint = "YOUR_END_POINT_NAME";

        /// <summary>
        /// The Deployment name
        /// </summary>
        internal const string deploymentName = "DEPLOYMENT_NAME";

        /// <summary>
        /// The API key
        /// </summary>
        internal const string key = "API_KEY";

        /// <summary>
        /// The kernal
        /// </summary>
        private IChatClient? client;

        /// <summary>
        /// The credential valid field
        /// </summary>
        private static bool isCredentialValid = false;

        /// <summary>
        /// The chat histroy
        /// </summary>
        private string? chatHistory;

        /// <summary>
        /// The uri result field
        /// </summary>
        //private Uri? uriResult;

        #endregion

        public AzureBaseService()
        {
            ValidateCredential();
        }

        #region Properties

        /// <summary>
        /// Gets or sets a value indicating the chat history object
        /// </summary>
        public string? ChatHistory
        {
            get
            {
                return chatHistory;
            }
            set
            {
                chatHistory = value;
            }
        }

        /// <summary>
        /// Gets or Set a value indicating whether an credentials are valid or not.
        /// Returns <c>true</c> if the credentials are valid; otherwise, <c>false</c>.
        /// </summary>
        public static bool IsCredentialValid
        {
            get
            {
                return isCredentialValid;
            }
            set
            {
                isCredentialValid = value;
            }
        }

        /// <summary>
        /// Gets or sets a value indicating the kernal object
        /// </summary>
        public IChatClient? Client
        {
            get
            {
                return client;
            }
            set
            {
                client = value;
            }
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Validate Azure Credentials
        /// </summary>
        private async void ValidateCredential()
        {
            #region Azure OpenAI
            // Use below method for Azure Open AI
            this.GetAzureOpenAIKernal();
            #endregion

            #endregion

            try
            {
                if (Client != null)
                {
                    await Client.GetResponseAsync("Hello, Test Check");
                }
            }
            catch (Exception)
            {
                // Handle any exceptions that indicate the credentials or endpoint are invalid.               
                //ShowAlertAsync();
                return;
            }

            IsCredentialValid = true;
        }

        #region Azure OpenAI
        /// <summary>
        /// To get the Azure open ai kernal method
        /// </summary>
        private void GetAzureOpenAIKernal()
        {
            try
            {
                var client = new AzureOpenAIClient(new Uri(endpoint), new AzureKeyCredential(key)).GetChatClient(deploymentName).AsIChatClient();
                this.client = client;
            }
            catch (Exception)
            {
                ShowAlertAsync();
            }
        }

        /// <summary>
        /// Show Alert Popup
        /// </summary>
        private async void ShowAlertAsync()
        {
            var page = Application.Current?.Windows[0].Page;
            if (page != null && !IsCredentialValid)
            {
                await page.DisplayAlertAsync("Alert", "The Azure API key or endpoint is missing or incorrect. Please verify your credentials. You can also continue with the offline data.", "OK");
            }
        }

        #endregion
    }
}
