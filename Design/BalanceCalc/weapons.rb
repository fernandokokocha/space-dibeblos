beam = game_weapon('Beam')
laser = game_weapon('Laser')
dog = game_weapon('Dog Launcher')
grenade = game_weapon('Plasma Grenade')
dog_values = GameData.raw.fetch('weapons').find { |w| w['name'] == 'Dog Launcher' }
grenade_values = GameData.raw.fetch('weapons').find { |w| w['name'] == 'Plasma Grenade' }
dog = dog.merge(kind: :dog, factors: [1.0, dog_values['secondaryHitDamage']], knock: dog_values['knockback'], reach: [1, 2, 2])
grenade = grenade.merge(kind: :grenade, dmg: 1.0, aoe: grenade_values['blastRadius'], reach: [1, 2, 4])
{
  'Beam (game)' => beam,
  'Laser (game)' => laser,
  'Dog: Fetch! (game)' => dog,
  'Plasma Grenade (game)' => grenade
}
