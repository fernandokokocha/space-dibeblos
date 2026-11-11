beam = model.data[:weapons].fetch('Beam')
laser = model.data[:weapons].fetch('Laser')
dog = model.data[:weapons].fetch('Dog Launcher')
grenade = model.data[:weapons].fetch('Plasma Grenade')
bazooka = model.data[:weapons].fetch('Binzooka')
grenade_values = GameData.raw.fetch('weapons').find { |w| w['name'] == 'Plasma Grenade' }
dog = dog.merge(kind: :dog)
grenade = grenade.merge(kind: :grenade, dmg: 1.0, aoe: grenade_values['blastRadius'])
{
  'Beam (game)' => beam,
  'Laser (game)' => laser,
  'Dog: Fetch! (game)' => dog,
  'Plasma Grenade (game)' => grenade,
  'Binzooka (game)' => bazooka
}
