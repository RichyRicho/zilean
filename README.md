# What is Zilean

<img src="docs/Writerside/images/zilean-logo.jpg" alt="zilean logo" width="300" height="300">

Zilean is a service that allows you to search for [DebridMediaManager](https://github.com/debridmediamanager/debrid-media-manager) sourced content shared by users.
This can then be configured as a Torznab indexer in your favorite content application.
Newly added is the ability for Zilean to scrape from your running Zurg instance, and from other running Zilean instances.

Documentation for zilean can be viewed at [https://ipromknight.github.io/zilean/](https://ipromknight.github.io/zilean/)

This fork fixes/adds the following stuff:

## Summary

Fixes DMM hashlist ingestion for the new HTML format, where the iframe contains a list UUID rather than the compressed hashlist data itself.

The processor now extracts the UUID, reads the corresponding compressed payload from `repo/lists/<UUID>.txt`, and decompresses it using the existing logic.

## Testing

* Successfully parsed 36 entries from a real DMM hashlist.
* Inserted 19 new torrents.
* Filtered 17 existing torrents as duplicates.
* Confirmed DMM internal tasks completed successfully.

