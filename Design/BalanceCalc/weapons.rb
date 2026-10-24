beam = game_weapon('Beam')
laser = game_weapon('Laser')
dog = game_weapon('Dog Launcher')
dog = dog.merge(kind: :dog, factors: [1.0, 0.5], knock: 2.0, reach: [1, 2, 2])
{
  'Beam (game)' => beam,
  'Laser (game)' => laser,
  'Dog: Fetch! (game)' => dog,
  'Plasma Grenade (proposal)' => beam.merge(kind: :grenade, cd: 2.0, dmg: 1.0, aoe: 1.2, reach: [1, 2, 4])
}
