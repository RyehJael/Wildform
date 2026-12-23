mergeInto(LibraryManager.library, {
    WildformGenome: function (code) {
        if (typeof window.wildformGenome === "function") window.wildformGenome(UTF8ToString(code));
    },
    WildformImportResult: function (ok, message) {
        if (typeof window.wildformImportResult === "function") window.wildformImportResult(!!ok, UTF8ToString(message));
    },
    WildformPortrait: function (uri) {
        if (typeof window.wildformPortrait === "function") window.wildformPortrait(UTF8ToString(uri));
    }
});
