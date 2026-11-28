# Multiple files for one dental operation

Add multiple image/PDF attachments to a single Dental Patient Operation by reusing the existing `AttachementFiles` table (`FormCode` DPO + `RecordId`), wiring multipart upload on Add/Edit, and showing/deleting files on Details.

## What we have today

- Add/Edit is a normal POST (not AJAX). [`submitDentalOperation()`](SCHM.Web/Scripts/dentalPatientOperation.js) validates treatment rows then submits `#dentalOperationForm`.
- The forms in [`Add.cshtml`](SCHM.Web/Views/DentalPatientOperation/Add.cshtml) and [`Edit.cshtml`](SCHM.Web/Views/DentalPatientOperation/Edit.cshtml) now use `enctype="multipart/form-data"` so files can be posted.
- [`DentalPatientOperation`](SCHM.Entities/DentalPatientOperation.cs) has no file fields. Child collections are syndromes and treatment items only.
- The app already stores many files per record in [`AttachementFiles`](SCHM.Entities/AttachementFile.cs) via `FormCode` + `RecordId`. Serial prefix is already `DPO` (`FormCode.Dental_Patient_Operation`).
- [`AttachementFileModel.SaveAttachementFile`](SCHM.Web/Models/AttachementFileModel.cs) writes to `/Uploads/{year}/{month}/` with a GUID filename, sets `RecordId`, and persists via `AttachementFileService.AddAttachementFile`.
- Product multi-image upload is a close UX analog (`multiple` file input + preview + delete on Edit), but it uses a dedicated `ProductImages` table. That extra table is not needed here because files belong to the **whole operation**, not a product/gallery with a primary image.

**Decision:** reuse `AttachementFiles` (no new table / no EF migration). Allowed types: images + PDF.

```mermaid
flowchart LR
  AddEdit[Add or Edit form] -->|multipart POST| Controller
  Controller --> SaveOp[Save DentalPatientOperation]
  SaveOp --> SaveFiles[Save each valid file]
  SaveFiles --> Disk["/Uploads/year/month/"]
  SaveFiles --> Db["AttachementFiles FormCode DPO RecordId operation.Id"]
  Details[Details and Edit] --> LoadFiles[GetFilesByFormCode DPO, id]
```

## UI changes

- Add `enctype = "multipart/form-data"` on Add and Edit forms.
- In [`_OperationForm.cshtml`](SCHM.Web/Views/DentalPatientOperation/_OperationForm.cshtml), add an **Attachments** block after treatment records:
  - `<input type="file" name="UploadedFiles" multiple accept=".jpg,.jpeg,.png,.gif,.webp,.pdf,image/*,application/pdf" />`
  - Client-side thumbnail preview for images; PDF names listed as chips.
- **Edit:** load existing files and show thumbnails (images) or a PDF icon/link, plus Delete (same pattern as Product Edit).
- **Details:** gallery + download links. Print stays text-only unless we later add small thumbnails.

## Server save/delete

- Add `HttpPostedFileBase[] UploadedFiles` and `IList<AttachementFile> ExistingFiles` on [`DentalPatientOperationModel`](SCHM.Web/Models/DentalPatientOperationModel.cs).
- After a successful `AddDentalPatientOperation` / `EditDentalPatientOperation` (operation Id is known), save files:
  - Allow `.jpg/.jpeg/.png/.gif/.webp/.pdf` only; skip empty slots.
  - Cap size (5 MB each) and count (20).
  - Write disk + insert `AttachementFile` with `FormCode = "DPO"`, `RecordId = operation.Id`.
- JSON action `DeleteAttachment(int id)` on [`DentalPatientOperationController`](SCHM.Web/Controllers/DentalPatientOperationController.cs): verify the file’s `FormCode` is `DPO`, then remove DB row and disk file.
- Load `ExistingFiles` in the model constructor used by Edit/Details.

## Request size

Default ASP.NET upload limit is 4 MB. Multiple images/PDFs will fail without raising it in [`SCHM.Web/Web.config`](SCHM.Web/Web.config):

- `httpRuntime maxRequestLength` (KB) — set to `51200` (50 MB)
- `system.webServer/security/requestFiltering/requestLimits maxAllowedContentLength` (bytes) — set to `52428800`

## Validation / edge cases

- Keep files optional.
- Invalid files are skipped with a flash/temp message rather than blocking the whole operation save.
- Soft-delete of the operation does not need to wipe files immediately; deleting a file on Edit removes that attachment only.
- On validation-failed Add/Edit redisplay, newly selected files are lost (browser limitation). User reselects; we will not add a temp-upload round-trip unless you want that later.
