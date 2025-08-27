using System.IO.Compression;

namespace Packman.Util.Cli.Orders;

internal static class OrderInput
{
    public static Stream OpenJsonStream(FileInfo input)
    {
        var ext = input.Extension.ToLowerInvariant();
        if (ext == ".zip")
        {
            var file = File.OpenRead(input.FullName);
            var archive = new ZipArchive(file, ZipArchiveMode.Read, leaveOpen: false);
            var entry =
                archive.Entries.FirstOrDefault(e =>
                    e.FullName.EndsWith(".json", StringComparison.OrdinalIgnoreCase)
                )
                ?? throw new InvalidOperationException(
                    $"No .json entry found in zip: {input.FullName}"
                );
            var entryStream = entry.Open();
            return new ZipEntryStream(file, archive, entryStream);
        }

        // plain JSON
        return File.OpenRead(input.FullName);
    }

    private sealed class ZipEntryStream(Stream file, ZipArchive archive, Stream inner) : Stream
    {
        public override bool CanRead => inner.CanRead;
        public override bool CanSeek => inner.CanSeek;
        public override bool CanWrite => false;
        public override long Length => inner.Length;
        public override long Position
        {
            get => inner.Position;
            set => inner.Position = value;
        }

        public override void Flush() => inner.Flush();

        public override int Read(byte[] buffer, int offset, int count) =>
            inner.Read(buffer, offset, count);

        public override long Seek(long offset, SeekOrigin origin) => inner.Seek(offset, origin);

        public override void SetLength(long value) => inner.SetLength(value);

        public override void Write(byte[] buffer, int offset, int count) =>
            throw new NotSupportedException();

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            inner.Dispose();
            archive.Dispose();
            file.Dispose();
        }
    }

    // Only .json and .json.zip are supported.
}
