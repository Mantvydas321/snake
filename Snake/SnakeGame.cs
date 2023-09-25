using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

namespace Snake;

public class SnakeGame : Game
{
	private const int BoardWidth = 40; // 800 / 20
	private const int BoardHeight = 24; // 480 / 20

	private int _screenWidth;
	private int _screenHeight;
	private int _segmentWidth;
	private int _segmentHeight;

	private SpriteFont font;
	private int score = 0;
	private GraphicsDeviceManager _graphics;
	private SpriteBatch _spriteBatch;
	private Texture2D _snakeTexture;
	private List<SnakeSegment> _snakeSegments = new List<SnakeSegment>();
	private DateTime _lastUpdate;
	private Direction _direction;
	private int _foodX;
	private int _foodY;
	private Random _random = new Random();
	private bool _alive;

	public SnakeGame()
	{
		_graphics = new GraphicsDeviceManager(this);
		Content.RootDirectory = "Content";
		IsMouseVisible = true;
	}

	protected override void Initialize()
	{
		// Get Screen size
		_screenWidth = GraphicsDevice.PresentationParameters.BackBufferWidth;
		_screenHeight = GraphicsDevice.PresentationParameters.BackBufferHeight;
		_segmentWidth = _screenWidth / BoardWidth;
		_segmentHeight = _screenHeight / BoardHeight;

		SnakeSegment snakeSegment = new SnakeSegment(10, 10);
		_snakeSegments.Add(snakeSegment);
		_lastUpdate = DateTime.Now;
		_direction = Direction.RIGHT;
		GenerateFood();
		_alive = true;

		base.Initialize();
	}

	protected override void LoadContent()
	{
		_spriteBatch = new SpriteBatch(GraphicsDevice);

		// Create snake texture  
		Texture2D snakeTexture = new Texture2D(GraphicsDevice, 1, 1);
		Color[] colorData = { Color.White };
		snakeTexture.SetData<Color>(colorData);
		_snakeTexture = snakeTexture;

		font = Content.Load<SpriteFont>("Fonts/File"); // Use the name of your sprite font file here instead of 'Score'.
	}

	protected override void Update(GameTime gameTime)
	{	
		KeyboardState keystate = Keyboard.GetState();
		if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || keystate.IsKeyDown(Keys.Escape))
			Exit();
		if(keystate.IsKeyDown(Keys.Up) && _direction != Direction.DOWN)
		{
			_direction = Direction.UP;
		}
		if (keystate.IsKeyDown(Keys.Left) && _direction != Direction.RIGHT)
		{
			_direction = Direction.LEFT;
		}
		if (keystate.IsKeyDown(Keys.Down) && _direction != Direction.UP)
		{
			_direction = Direction.DOWN;
		}
		if (keystate.IsKeyDown(Keys.Right) && _direction != Direction.LEFT)
		{
			_direction = Direction.RIGHT;
		}

		TimeSpan since = DateTime.Now - _lastUpdate;
		if (since.Milliseconds > 100 && _alive)
		{
			SnakeSegment head = _snakeSegments[0];
			SnakeSegment newHead;
			if (_direction == Direction.UP)
			{
				newHead = new SnakeSegment(head.X, head.Y - 1);
			}
			else if (_direction == Direction.RIGHT)
			{
				newHead = new SnakeSegment(head.X + 1, head.Y);
			}
			else if (_direction == Direction.DOWN)
			{
				newHead = new SnakeSegment(head.X, head.Y + 1);
			}
			else
			{
				newHead = new SnakeSegment(head.X - 1, head.Y);
			}
			if(newHead.X < 0 || newHead.X >= BoardWidth)
			{
				_alive = false;
				return;
			}
			if(newHead.Y < 0 || newHead.Y >= BoardHeight)
			{
				_alive = false;
				return;
			}
			foreach(SnakeSegment segment in _snakeSegments)
			{
				if(newHead.X == segment.X && newHead.Y == segment.Y)
				{
					_alive = false;
					return;
				}
			}

			_snakeSegments.Insert(0, newHead);
			if(newHead.X == _foodX && newHead.Y == _foodY)
			{
				GenerateFood();
			}
			else
			{
				_snakeSegments.RemoveAt(_snakeSegments.Count - 1);
			}
			_lastUpdate = DateTime.Now;


		}

		base.Update(gameTime);
	}

	protected override void Draw(GameTime gameTime)
	{
		GraphicsDevice.Clear(Color.Black);
		_spriteBatch.Begin();
		foreach (SnakeSegment segment in _snakeSegments)
		{
			Rectangle rect = new Rectangle(segment.X * _segmentWidth, segment.Y * _segmentHeight, _segmentWidth, _segmentHeight);
			_spriteBatch.Draw(_snakeTexture, rect, Color.White);
		}
		Rectangle foodrect = new Rectangle(_foodX * _segmentWidth, _foodY * _segmentHeight, _segmentWidth, _segmentHeight);
		_spriteBatch.Draw(_snakeTexture, foodrect, Color.Green);
		if(_alive == false)
		{
			_spriteBatch.DrawString(font, "Game Over!", new Vector2(200, 200), Color.Red);
		}
		_spriteBatch.End();



		base.Draw(gameTime);
	}

	private void GenerateFood()
	{
		_foodX = _random.Next(0, BoardWidth);
		_foodY = _random.Next(0, BoardHeight);
	}
}