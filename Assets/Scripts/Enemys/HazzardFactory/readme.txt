Minor Hazard System – Design Description
Purpose

The Minor Hazard System manages all small enemies, obstacles, and interactive objects that appear inside a screen but do not define the screen structure.

These hazards create challenge, timing pressure, and environmental variety during traversal.

They can:

block the player

slow the player

damage the player

dirty the player

trigger a round-based battle

act as moving or temporary obstacles

act as pickups or rewards

The system must support biome-based spawning, regional variation, day/night behavior, and terrain-specific spawn points.

1. Entity Classification

Each minor hazard belongs to one entity type.

Entity Type

Defines what the hazard represents in the world.

Types:

Human
Example: guard, hunter, farmer, miner

Animal
Example: scorpion, snake, bird, duck, crocodile

Monster
Example: ghost, slime, forest spirit, desert worm

Object
Example: rolling log, falling rock, steam pipe, trap

This classification is mostly used for battle logic, story context, and biome fitting.

2. Hazard Category

Defines the gameplay role of the hazard.

Categories discovered so far:

Blocker / Guard

Static or slow object that blocks the player path.

Examples:

guard NPC

cow in farm biome

fallen tree

Player must:

jump over

climb

fight

go around

Area Slow (Environmental Hazard)

A terrain area that slows movement.

Examples:

spider web

bushes

mud

deep snow

Effect:

reduces running speed

sometimes applies dirty status

Dropper / Hanger

Object or creature that drops from above.

Examples:

snake from tree

bat from cave ceiling

falling rock

Behavior:

waits above player

drops when player enters trigger area

Darter / Flyer

Moves quickly across the screen.

Examples:

rolling logs (Pitfall)

birds

thrown barrels

Behavior:

enters from one side

crosses screen

disappears

Patroller

Moves back and forth on ground.

Examples:

Goomba-style enemy

roaming animal

guard patrol

Behavior:

walks until edge or obstacle

turns around

Chaser / Follower

Enemy that actively follows player.

Example:

Pitfall scorpion

Behavior:

detects player

moves toward player

Mover

Dynamic object or platform.

Examples:

moving platform

disappearing platform

appearing platform

These may assist or hinder player movement.

Pickup

Collectible items.

Examples:

treasure

food

keys

artifacts

Pickups usually have no hazard behavior, but use the same spawn system.

Jumper

Stationary object that jumps upward or outward.

Examples:

piranha plant

trap creature in hole

popping enemy

Behavior:

hides

pops out periodically

Smoker / Particle Hazard

Hazard emitting particles or gases.

Examples:

steam pipe

swamp gas

chimney smoke

toxic vent

Effects:

harm

dirty

slow

3. Impact Types

Each hazard can apply one or more impact effects when interacting with the player.

Time Penalty

Reduces remaining time or slows progress.

Example:

spider web

sticky mud

Dirty (Hygiene)

Reduces player charm or cleanliness.

Effects may require:

washing

cleaning

visiting safe zones

Examples:

swamp gas

mud

sewer water

Harm

Reduces player health.

Examples:

animals

traps

falling objects

Trigger Battle

Starts a round-based battle encounter.

Used when interacting with:

guards

monsters

aggressive animals

Battle system uses:

emotional states

zodiac system

Traversal system does not use them.

4. Environmental Conditions

Hazards appear only in certain environments.

Biome

Defines ecological setting.

Biomes currently planned:

City

Rural / Farm

Forest

Desert

Swamp

Mountain

Ice

Snow

Biome determines:

which hazards are allowed

visual style

animals and objects

Example:

Forest biome may spawn:

snakes

falling branches

spider webs

Region

Represents real-world or fictional location.

Hierarchy example:

World
  Continent
    Region
      Country


Region influences:

culture

enemy type

architecture

animals

Example:

Japan region → different guards than desert region.

5. Time Conditions

Hazards can depend on time of day.

Day

Example hazards:

birds

farm animals

workers

travelers

Night

Example hazards:

ghosts

bats

smugglers

nocturnal animals

Always

Hazards that appear at any time.

6. Spawn Locations (Very Important)

Spawn locations determine where hazards appear relative to terrain.

These are crucial for Pitfall-style gameplay.

Possible spawn points:

Hilltop

Appears on elevated terrain.

Examples:

guard

rock

Cave

Inside cave entrances or ceilings.

Examples:

bats

falling rocks

Valley

Lower terrain areas.

Examples:

snakes

mud

Trees

Spawn from trees.

Examples:

snakes

monkeys

falling fruit

Ground

Basic ground-level spawn.

Examples:

patrollers

animals

Water Edge

Near water hazards.

Examples:

crocodiles

ducks

logs

Ceiling

Hanging hazards.

Examples:

stalactites

bats

traps

7. Behavior Pattern

Defines how the hazard moves or acts.

Examples:

static

patrol

chase

drop

cross-screen

pop-up

emit particles

oscillate

disappear/reappear

These patterns can be implemented as reusable movement behaviors.

8. Relationship With Major Obstacles

Minor hazards often appear around the Big 4 obstacles.

Examples:

Quicksand screen:

snakes

swamp gas

Stepstone pond:

ducks

crocodiles

barrels

Ride lake:

birds

falling coconuts

Pitfalls:

guards

ladder enemies

9. Interaction With Round-Based Battle System

Only hazards with TriggerBattle impact type interact with the combat system.

Those hazards become Combat Entities during battle and use:

emotional states

zodiac modifiers

combat stats

Traversal hazards ignore these systems.

10. Summary

The Minor Hazard System manages:

enemies

obstacles

traps

pickups

It supports:

biome filtering

regional variation

day/night conditions

terrain spawn locations

movement patterns

impact effects

This system works alongside the Major Obstacle System, which includes:

quicksand ( shrinking / growing lake or pond <= atari pitfall)

stepstone ponds ( lake with crocodiles <= pitfall , crocodiles may also be rocks, ducks, barrels , seals , hippos)

ride lakes ( lake with liana <= pitfall , liana may be replaced with raft, boat, zip-line ... )

pitfalls ( holes , manholes leading into caves beneath )

Together they form the dynamic screen gameplay of the Pitfall-style platformer.

Technical Implementation



The Minor Hazard System is implemented using a data-driven architecture built on Unity ScriptableObjects and Prefabs. Each hazard is defined through a ScriptableObject data asset that describes its properties, including hazard category, entity type (human, animal, monster, object), biome and region restrictions, day/night conditions, spawn locations, behavior patterns, and impact effects. This data asset references a Prefab, which represents the visual and physical object that appears in the game world.

The prefab contains the necessary components and scripts that execute the behavior described by the data asset. These scripts handle movement patterns such as patrol, chase, drop, or screen-crossing. Hazards that require visual motion may use code-driven animations (for example sprite flipping, scaling, or oscillation) or simple frame-based sprite animations. More complex effects such as smoke, gas, or steam hazards use particle systems.

This separation between data (ScriptableObjects) and runtime objects (Prefabs) allows hazards to be configured and expanded without modifying code. Designers can create new hazards by combining existing behaviors, animations, and prefabs while reusing the same underlying systems.
