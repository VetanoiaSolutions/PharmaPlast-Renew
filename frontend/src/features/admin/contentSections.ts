/**
 * The editable page sections and the fields each one uses. The API stores every item in the same shape (ContentItem);
 * this registry decides labels, help text and which inputs the admin form shows. Keys must match what the pages read.
 */
export type FieldKey = 'title' | 'subtitle' | 'body' | 'image' | 'video' | 'link'

export interface FieldDef {
  key: FieldKey
  label: string
  hint?: string
  /** Text fields only: false = a single, language-neutral value (e.g. a number). Default true (English + Arabic). */
  bilingual?: boolean
  /** subtitle only: render a <select> with these values. */
  options?: { value: string; label: string }[]
  /** body only: plain text lines instead of HTML. */
  plain?: boolean
  /** link only: hide the button-text inputs. */
  noLinkText?: boolean
  required?: boolean
}

export interface SectionDef {
  key: string
  page: 'Home' | 'About' | 'Careers' | 'Contact' | 'Footer'
  label: string
  help: string
  /** false = the section holds a single item. */
  multiple: boolean
  fields: FieldDef[]
}

const image = (hint: string, required = false): FieldDef => ({ key: 'image', label: 'Image', hint, required })

export const contentSections: SectionDef[] = [
  { key: 'home.hero', page: 'Home', label: 'Banner slider', multiple: true,
    help: 'Large slides at the top of the home page. They rotate automatically.',
    fields: [image('Wide photo, at least 1600 px wide. Text is shown over its left side.', true),
      { key: 'title', label: 'Small heading', hint: 'Short line above the headline, e.g. "Pharmaplast".' },
      { key: 'subtitle', label: 'Headline' },
      { key: 'link', label: 'Button link', hint: 'A page of this site ("/about", "/products", "/category/foot-care-2") or a full https:// link.' }] },
  { key: 'home.facility', page: 'Home', label: 'Inside Pharmaplast (factory photos)', multiple: true,
    help: 'Photo strip of production lines, warehouses and laboratories.',
    fields: [image('Portrait or square photo.', true), { key: 'title', label: 'Caption' }] },
  { key: 'home.event', page: 'Home', label: 'Event banner', multiple: false,
    help: 'Heading and banner for the next exhibition or event. Hide or delete it when the event is over.',
    fields: [{ key: 'title', label: 'Heading', required: true }, { key: 'subtitle', label: 'Text under the heading' },
      image('Wide banner image.'), { key: 'link', label: 'Link when the banner is clicked', noLinkText: true }] },
  { key: 'home.event-gallery', page: 'Home', label: 'Event photos', multiple: true,
    help: 'Photos shown under the event banner.',
    fields: [image('Landscape photo.', true), { key: 'title', label: 'Description', hint: 'Describes the photo for screen readers.' }] },
  { key: 'home.featured', page: 'Home', label: 'Featured product', multiple: false,
    help: 'Product spotlight with a video (or an image).',
    fields: [{ key: 'subtitle', label: 'Small label above the title' }, { key: 'title', label: 'Title', required: true }, { key: 'body', label: 'Text' },
      { key: 'video', label: 'Video', hint: 'YouTube or Vimeo link.' }, image('Shown when there is no video.'),
      { key: 'link', label: 'Button link' }] },
  { key: 'home.best-sellers', page: 'Home', label: 'Best selling products', multiple: true,
    help: 'Tiles that link to a product or category. Four look best.',
    fields: [image('Product photo on a white or transparent background.', true), { key: 'title', label: 'Name', required: true },
      { key: 'link', label: 'Link', hint: 'e.g. /product/pharmapore-pu-exsorb or /category/fiberglass-cast', noLinkText: true }] },
  { key: 'home.catalogues', page: 'Home', label: 'Catalogue downloads', multiple: true,
    help: 'Download buttons for the full catalogues.',
    fields: [{ key: 'title', label: 'Button text', required: true },
      { key: 'link', label: 'File link', hint: 'Google Drive or PDF link (https://...).', noLinkText: true, required: true }] },
  { key: 'home.stats', page: 'Home', label: 'Numbers', multiple: true,
    help: 'Key figures shown in a blue band.',
    fields: [{ key: 'subtitle', label: 'Number', hint: 'e.g. 450 or 95+', bilingual: false, required: true }, { key: 'title', label: 'Label', required: true }] },

  { key: 'about.intro', page: 'About', label: 'Introduction', multiple: false,
    help: 'Top of the About page: title, mission line, short text and a video.',
    fields: [{ key: 'title', label: 'Title', required: true }, { key: 'subtitle', label: 'Mission line' }, { key: 'body', label: 'Text' },
      { key: 'video', label: 'Video', hint: 'YouTube or Vimeo link.' }, image('Shown when there is no video.')] },
  { key: 'about.sections', page: 'About', label: 'Sections', multiple: true,
    help: 'Text blocks below the introduction (history, production, certificates, policies). Image and text alternate sides.',
    fields: [{ key: 'title', label: 'Heading' }, { key: 'body', label: 'Text' }, image('Optional.'),
      { key: 'video', label: 'Video', hint: 'YouTube/Vimeo link or an uploaded file (/uploads/...mp4). Shown instead of the image.' }] },

  { key: 'careers.jobs', page: 'Careers', label: 'Open positions', multiple: true,
    help: 'Job openings. Hide a job (untick Visible) when it is filled.',
    fields: [{ key: 'title', label: 'Job title', required: true }, { key: 'body', label: 'Description' }, image('Optional photo.'),
      { key: 'link', label: 'Apply link', hint: 'Application form (https://...) or mailto:hr@...' }] },

  { key: 'contact.details', page: 'Contact', label: 'Contact details', multiple: true,
    help: 'Addresses, phone numbers and emails. Shown on the contact page and in the footer of every page.',
    fields: [{ key: 'subtitle', label: 'Type', bilingual: false, required: true,
        options: [{ value: 'address', label: 'Address' }, { value: 'phone', label: 'Phone' }, { value: 'email', label: 'Email' }] },
      { key: 'title', label: 'Label', hint: 'e.g. "Factory" or "Sales".' },
      { key: 'body', label: 'Values', hint: 'One address, phone number or email per line.', plain: true, required: true }] },
  { key: 'contact.map', page: 'Contact', label: 'Map', multiple: false,
    help: 'Google map under the contact form.',
    fields: [{ key: 'link', label: 'Map link', noLinkText: true, required: true,
      hint: 'https://maps.google.com/maps?q=<address>&output=embed  (or a Google Maps "Embed a map" link)' }] },

  { key: 'site.footer', page: 'Footer', label: 'Footer background', multiple: false,
    help: 'Photo behind the footer of every page. A dark blue layer is added on top so the text stays readable.',
    fields: [image('Wide photo, at least 1600 px wide.', true)] },
]

export const sectionByKey = (key: string | null) => contentSections.find(s => s.key === key)
