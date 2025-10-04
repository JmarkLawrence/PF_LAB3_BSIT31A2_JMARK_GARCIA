# Character Images Directory

This directory contains character images for the Greed Island Cards Collection.

## Adding Character Images

To add character images for your cards:

1. **Download or create character images** from Hunter x Hunter
2. **Name them appropriately** (e.g., `gon.jpg`, `killua.png`)
3. **Place them in this directory**
4. **Update the ImageUrl** in your card records to point to these files

## Recommended Image Specifications

- **Format**: JPG, PNG, or WebP
- **Size**: 400x600 pixels (card aspect ratio)
- **Quality**: High resolution for best display
- **File Size**: Under 2MB for optimal loading

## Sample Images

The following sample images are referenced in the seed data:
- `gon.jpg` - Gon Freecss
- `killua.jpg` - Killua Zoldyck  
- `kurapika.jpg` - Kurapika
- `leorio.jpg` - Leorio Paradinight
- `hisoka.jpg` - Hisoka Morow

## Usage in Views

Images are displayed using:
```html
<img src="@Model.ImageUrl" alt="@Model.CharacterName" class="img-fluid rounded">
```

## TODO for Students

- [ ] Add actual Hunter x Hunter character images
- [ ] Style images to look like Greed Island cards
- [ ] Implement image upload functionality
- [ ] Add image validation and error handling
- [ ] Optimize images for web display
