beam = game_weapon('Beam')
laser = game_weapon('Laser')
dog = game_weapon('Dog Launcher')
{
  'Beam (game)' => beam,
  'Laser (game)' => laser,
  'Dog Launcher (game)' => dog,
  'Dog: Fetch! (proposal)' => dog.merge(kind: :dog, cd: 1.5, factors: [1.0, 0.5], knock: 2.0, reach: [1, 2, 2]),
  'Plasma Grenade (proposal)' => beam.merge(kind: :grenade, cd: 2.0, dmg: 1.0, aoe: 1.2, reach: [1, 2, 4])
}
