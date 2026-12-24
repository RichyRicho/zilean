# What is Zilean

<img src="docs/Writerside/images/zilean-logo.jpg" alt="zilean logo" width="300" height="300">

Zilean is a service that allows you to search for [DebridMediaManager](https://github.com/debridmediamanager/debrid-media-manager) sourced content shared by users.
This can then be configured as a Torznab indexer in your favorite content application.
Newly added is the ability for Zilean to scrape from your running Zurg instance, and from other running Zilean instances.

Documentation for zilean can be viewed at [https://ipromknight.github.io/zilean/](https://ipromknight.github.io/zilean/)

The `low-memory` branch (this fork) changes five things:

- The IMDb title index is kept on disk (`data/imdb-index`) and reused until the titles are imported again, instead of being rebuilt in memory for every ingested file. Matching is unchanged.
- The IMDb title list is really downloaded again, every 7 days. Before, the first copy was kept forever.
- Only new or changed hashlists are copied after a pull, instead of all of them at every sync.
- Lists are unpacked without dropping letters (fix by Leonardo Mora Castro, from [h1n054ur/zilean](https://github.com/h1n054ur/zilean)); before, about 4% of the info hashes were damaged.
- The image is built by GitHub and kept at `ghcr.io/richyricho/zilean`.

The fork it is based on fixes/adds the following stuff:

- Use `git clone` and `git pull` for incremental download instead of downloading whole repo again and again
- Add `GITHUB_TOKEN` for authed requests
- Add retry with sequential backoff for repo pull to handle errors

---


<a href='https://ko-fi.com/W7W616IBNG' target='_blank'><img height='36' style='border:0px;height:36px;' src='https://storage.ko-fi.com/cdn/kofi5.png?v=6' border='0' alt='Buy Me a Coffee at ko-fi.com' /></a>
