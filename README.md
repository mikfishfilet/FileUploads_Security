# ImageLibrary

## Project Description

ImageLibrary is an ASP.NET Core Razor Pages application that allows users to upload and view images in a gallery. Users can enter a title for an image, select a JPG or PNG file, and upload it. The application saves the image file and stores its title and filename in a JSON file.

## Features

- Upload images with a title.
- Accepts JPG and PNG image files only.
- Checks that uploaded images are smaller than 2 MB.
- Saves uploaded images in `wwwroot/uploads`.
- Stores image information in `data/images.json`.
- Displays uploaded images and their titles on the Gallery page.
- Uses an anti-forgery token to help protect the upload form.

## Technologies Used

- C#
- ASP.NET Core Razor Pages
- HTML
- Bootstrap
- JSON
- Visual Studio 2022

## Project Structure

- `Models/ImageRecord.cs` — Defines the image filename and title.
- `Pages/Upload.cshtml` — Displays the image upload form.
- `Pages/Upload.cshtml.cs` — Validates and processes uploaded images.
- `Pages/Gallery.cshtml` — Displays uploaded images and titles.
- `Pages/Gallery.cshtml.cs` — Reads image information from the JSON file.
- `wwwroot/uploads/` — Stores uploaded image files.
- `data/images.json` — Stores image titles and filenames.

## Screenshots
<img width="318" height="351" alt="image" src="https://github.com/user-attachments/assets/ba9ecb1f-40ad-4826-a7b5-82f35ec899e1" />
<img width="422" height="533" alt="image" src="https://github.com/user-attachments/assets/7fc43d93-dbf5-4012-9b4d-5888cd1f3b82" />

## How to Run the Project

1. Clone or download this repository.
2. Open the project in Visual Studio.
3. Build the solution.
4. Run the application.
5. Select **Upload** to upload an image with a title.
6. Select **Gallery** to view uploaded images.

## Validation

The upload form checks that:
- A title has been entered.
- An image has been selected.
- The image is smaller than 2 MB.
- The file extension is JPG or PNG.

## What I Learned

This project helped me practice building an ASP.NET Core Razor Pages application, handling file uploads, validating user input, saving files to a web application folder, and storing information in JSON. I also learned how to display saved images dynamically on a gallery page.
