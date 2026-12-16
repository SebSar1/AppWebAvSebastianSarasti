using System;
using System.Collections.Generic;
using System.Net;
using System.Web.Http;
using WebApiPoliMusicRestXMLV4.Models;
using WebApiPoliMusicRestXMLV4.Repositories;

namespace WebApiPoliMusicRestXMLV4.Controllers
{
    /// <summary>
    /// REST endpoints for dbo.TBL_SONG. XML is the default response format.
    /// </summary>
    public class SongsController : ApiController
    {
        private readonly ISongRepository _repository;

        public SongsController()
            : this(new SongRepository())
        {
        }

        public SongsController(ISongRepository repository)
        {
            if (repository == null)
            {
                throw new ArgumentNullException("repository");
            }

            _repository = repository;
        }

        // GET api/songs
        public IEnumerable<Song> Get()
        {
            return _repository.GetAll();
        }

        // GET api/songs/5
        public IHttpActionResult Get(int id)
        {
            var song = _repository.GetById(id);

            if (song == null)
            {
                return NotFound();
            }

            return Ok(song);
        }

        // POST api/songs
        public IHttpActionResult Post([FromBody] Song song)
        {
            if (song == null)
            {
                return BadRequest("A song payload is required.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var created = _repository.Create(song);
            var location = new Uri(Request.RequestUri, "/api/songs/" + created.IdSong);

            return Created(location, created);
        }

        // PUT api/songs/5
        public IHttpActionResult Put(int id, [FromBody] Song song)
        {
            if (song == null)
            {
                return BadRequest("A song payload is required.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (_repository.GetById(id) == null)
            {
                return NotFound();
            }

            song.IdSong = id;

            if (!_repository.Update(song))
            {
                return NotFound();
            }

            return Ok(song);
        }

        // DELETE api/songs/5
        public IHttpActionResult Delete(int id)
        {
            if (!_repository.Delete(id))
            {
                return NotFound();
            }

            return StatusCode(HttpStatusCode.NoContent);
        }

        // POST api/songs/5/play
        [HttpPost]
        [Route("api/songs/{id:int}/play")]
        public IHttpActionResult Play(int id)
        {
            var song = _repository.RegisterPlay(id);

            if (song == null)
            {
                return NotFound();
            }

            return Ok(song);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _repository != null)
            {
                _repository.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
